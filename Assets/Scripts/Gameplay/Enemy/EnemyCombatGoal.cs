using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;
using SoulsLike.Core;
using SoulsLike.Gameplay.Combat;
using SoulsLike.Gameplay.Entities;
using SoulsLike.Gameplay.World;

namespace SoulsLike.Gameplay.Enemy
{
    /// <summary>Owns the combat goal: spacing, attack pacing, the running attack and the approach over ladders.</summary>
    public sealed class EnemyCombatGoal
    {
        private const float FACING_ANGLE = 20f;
        private const float COMBAT_FACING_SPEED = 120f;

        private readonly EnemyActor _actor;
        private readonly EnemyNavigationMotor _motor;
        private readonly EnemySteering _steering;
        private readonly EnemyActionExecutor _executor;
        private readonly EnemyPerception _perception;
        private readonly EnemyActionSelector _actionSelector;
        private readonly EnemyRandomStreams _randomStreams;
        private readonly EnemyGroupCoordinator _groupCoordinator;
        private readonly CombatDefenseComponent _defense;
        private readonly LadderClimber _ladderClimber;
        private readonly LadderSystem _ladderSystem;
        private readonly IEntityLocator _entityLocator;
        private readonly IGameplayClock _clock;

        private float _postActionDecisionUntil;
        private float _firstAttackReadyTime;
        private Vector3 _committedAttackPoint;
        private int _startedAttackCount;
        private bool _hasStartedAttack;
        private EnemyCombatMovement? _committedSpacingMovement;
        private float _spacingCommitmentUntil;

        public EnemyCombatGoal(
            EnemyActor actor,
            EnemyNavigationMotor motor,
            EnemySteering steering,
            EnemyActionExecutor executor,
            EnemyPerception perception,
            EnemyActionSelector actionSelector,
            EnemyRandomStreams randomStreams,
            EnemyGroupCoordinator groupCoordinator,
            CombatDefenseComponent defense,
            LadderClimber ladderClimber,
            LadderSystem ladderSystem,
            IEntityLocator entityLocator,
            IGameplayClock clock)
        {
            _actor = actor;
            _motor = motor;
            _steering = steering;
            _executor = executor;
            _perception = perception;
            _actionSelector = actionSelector;
            _randomStreams = randomStreams;
            _groupCoordinator = groupCoordinator;
            _defense = defense;
            _ladderClimber = ladderClimber;
            _ladderSystem = ladderSystem;
            _entityLocator = entityLocator;
            _clock = clock;
        }

        public void Enter()
        {
            _postActionDecisionUntil = 0f;
            _hasStartedAttack = false;
            _firstAttackReadyTime = 0f;
        }

        public void ClearSpacing()
        {
            _committedSpacingMovement = null;
            _spacingCommitmentUntil = 0f;
        }

        public void Decide(
            long targetEntityId,
            Vector3 targetPosition,
            Vector3 combatTarget,
            bool hasLineOfSight,
            float now)
        {
            if (now < _postActionDecisionUntil)
            {
                return;
            }

            Vector3 toTarget = combatTarget - _actor.transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            float angle = Vector3.Angle(_actor.transform.forward, toTarget);
            EnemyMove move = null;
            EnemyCombatMovement movement = ResolveCombatMovement(
                distance,
                angle,
                hasLineOfSight,
                now,
                out move);
            switch (movement)
            {
                case EnemyCombatMovement.Approach:
                    if (TryStartLadderTraversal(targetEntityId, targetPosition))
                    {
                        return;
                    }

                    float approachSpeed = distance > 4f
                        ? _actor.BehaviourProfile.CombatRunSpeed
                        : _actor.BehaviourProfile.CombatWalkSpeed;
                    _motor.SetSpeed(approachSpeed);
                    _steering.MoveTo(BiasCombatDestinationTowardHome(targetPosition));
                    return;
                case EnemyCombatMovement.WalkBack:
                case EnemyCombatMovement.Retreat:
                    _postActionDecisionUntil = 0f;
                    _motor.SetSpeed(_actor.BehaviourProfile.CombatWalkSpeed);
                    _steering.MoveTo(BiasCombatDestinationTowardHome(
                        _actor.transform.position
                        + (toTarget.sqrMagnitude > 0f
                            ? -toTarget.normalized
                            : -_actor.transform.forward)
                        * _actor.BehaviourProfile.StrafeDistance));
                    return;
                case EnemyCombatMovement.CircleLeft:
                case EnemyCombatMovement.CircleRight:
                    _motor.SetSpeed(_actor.BehaviourProfile.CombatWalkSpeed);
                    CircleCombatTarget(toTarget, movement);
                    return;
                case EnemyCombatMovement.Attack:
                    _motor.Stop();
                    if (!CanStartAttack(now))
                    {
                        return;
                    }

                    float attackFacingTolerance = _actor.BehaviourProfile.AttackFacingAngle;
                    if (angle > attackFacingTolerance)
                    {
                        float signedAngle = Vector3.SignedAngle(_actor.transform.forward, toTarget, Vector3.up);
                        float turnInPlaceThreshold = _actor.BehaviourProfile.TurnInPlaceAngleThreshold;
                        if (turnInPlaceThreshold > 0f
                            && Mathf.Abs(signedAngle) >= turnInPlaceThreshold
                            && _executor.TryPlayTurn(signedAngle, now))
                        {
                            return;
                        }

                        _steering.Face(combatTarget, COMBAT_FACING_SPEED, Time.deltaTime);
                        return;
                    }

                    if (_actor.BehaviourProfile.UsesPressureSlot
                        && !_groupCoordinator.TryAcquirePressureSlot(_actor, now))
                    {
                        _motor.SetSpeed(_actor.BehaviourProfile.CombatWalkSpeed);
                        CircleCombatTarget(
                            toTarget,
                            _randomStreams.NextMovementBool()
                                ? EnemyCombatMovement.CircleLeft
                                : EnemyCombatMovement.CircleRight);
                        return;
                    }

                    if (_executor.TryStart(move))
                    {
                        _committedAttackPoint = combatTarget;
                        return;
                    }

                    _groupCoordinator.ReleasePressureSlot(_actor);

                    return;
                case EnemyCombatMovement.Guard:
                case EnemyCombatMovement.Hold:
                    _motor.Stop();
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(movement), movement, null);
            }
        }

        /// <summary>Keeps facing the remembered target between decisions.</summary>
        public void Tick(float now, float deltaTime)
        {
            if (!_perception.TryGetRecentMemory(
                    now,
                    out EnemyMemory memory))
            {
                return;
            }

            Vector3 lockTarget = memory.LastKnownLockPoint;
            Vector3 toLock = lockTarget - _actor.transform.position;
            toLock.y = 0f;
            float distance = toLock.magnitude;
            bool spacingMovementActive = now < _spacingCommitmentUntil
                && (_committedSpacingMovement is EnemyCombatMovement.WalkBack
                    or EnemyCombatMovement.CircleLeft
                    or EnemyCombatMovement.CircleRight);
            if (toLock.sqrMagnitude > 0.01f)
            {
                float signedAngle = Vector3.SignedAngle(_actor.transform.forward, toLock, Vector3.up);
                float turnInPlaceThreshold = _actor.BehaviourProfile.TurnInPlaceAngleThreshold;
                if (!_executor.IsActionRunning && !_executor.IsHitReactionRunning && !_executor.IsTurnRunning
                    && _motor.WorldVelocity.sqrMagnitude < 0.05f
                    && !spacingMovementActive
                    && distance >= _actor.BehaviourProfile.PreferredRangeMin
                    && turnInPlaceThreshold > 0f
                    && Mathf.Abs(signedAngle) >= turnInPlaceThreshold)
                {
                    if (_executor.TryPlayTurn(signedAngle, now))
                    {
                        return;
                    }
                }
            }

            if (!_executor.IsTurnRunning)
            {
                _steering.Face(memory.LastKnownLockPoint, COMBAT_FACING_SPEED, deltaTime);
            }
        }

        /// <summary>Runs the current attack: tracking, pressure slot and follow-up. Returns false when the target is lost.</summary>
        public bool TickCommittedAction(float now, float deltaTime)
        {
            if (_actor.BehaviourProfile.UsesPressureSlot
                && _executor.CurrentMoveStarted)
            {
                _groupCoordinator.RenewPressureSlot(_actor, now);
            }

            bool observed = _perception.TryObserve(
                _actor.transform.position,
                _actor.transform.forward,
                _actor.BehaviourProfile,
                now,
                out TargetObservation observation);
            if (observed)
            {
                _groupCoordinator.BroadcastAllyAlert(
                    _actor,
                    observation.Position,
                    now);
            }

            if (!_perception.IsRememberedTargetAlive())
            {
                _perception.ClearMemory();
                _executor.Interrupt(EnemyInterruptReason.LostTarget);
                return false;
            }

            if (!_perception.TryGetRecentMemory(now, out _))
            {
                return true;
            }

            if (_executor.TrackingOpen && observed)
            {
                _committedAttackPoint = observation.LockPoint;
            }

            Vector3 lockPoint = _committedAttackPoint;

            if (_executor.TrackingOpen)
            {
                float turnSpeed = _executor.CurrentTurnSpeed;
                if (turnSpeed > 0f)
                {
                    _steering.Face(lockPoint, turnSpeed, deltaTime);
                }
            }
            if (!_executor.ComboWindowOpen)
            {
                return true;
            }

            Vector3 toTarget = lockPoint - _actor.transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            float angle = Vector3.Angle(_actor.transform.forward, toTarget);
            EnemyMove followUp = _actionSelector.Choose(
                _actor.Moveset.Moves,
                distance,
                angle,
                observed,
                _executor.CurrentMove,
                true,
                now);
            if (followUp != null)
            {
                _executor.TryQueue(followUp);
            }

            return true;
        }

        public void OnActionStarted(EnemyMove move)
        {
            _actionSelector.CommitStarted(move, _clock.Now);
            _hasStartedAttack = true;
            _startedAttackCount++;
        }

        public void OnActionCompleted(EnemyMove move)
        {
            if (_executor.Mode == EnemyExecutionMode.Locomotion)
            {
                _committedAttackPoint = default;
                _groupCoordinator.ReleasePressureSlot(_actor);
                _postActionDecisionUntil = _clock.Now + _actor.BehaviourProfile.PostActionDecisionDelaySeconds;
            }
        }

        public void OnActionInterrupted(EnemyInterruptReason reason)
        {
            _committedAttackPoint = default;
            _groupCoordinator.ReleasePressureSlot(_actor);
            _postActionDecisionUntil = _clock.Now + _actor.BehaviourProfile.PostActionDecisionDelaySeconds;
        }

        private EnemyCombatMovement ResolveCombatMovement(
            float distance,
            float angle,
            bool hasLineOfSight,
            float now,
            out EnemyMove move)
        {
            move = null;
            if (!hasLineOfSight)
            {
                _committedSpacingMovement = null;
                move = _actionSelector.Choose(
                    _actor.Moveset.Moves,
                    distance,
                    angle,
                    false,
                    null,
                    false,
                    now);
                return move != null
                    ? EnemyCombatMovement.Attack
                    : EnemyCombatMovement.Approach;
            }

            if (distance < _actor.BehaviourProfile.PreferredRangeMin)
            {
                if (now < _spacingCommitmentUntil
                    && (_committedSpacingMovement is EnemyCombatMovement.WalkBack
                        or EnemyCombatMovement.CircleLeft
                        or EnemyCombatMovement.CircleRight))
                {
                    return _committedSpacingMovement.Value;
                }

                _committedSpacingMovement = _randomStreams.NextMovementBool()
                    ? EnemyCombatMovement.WalkBack
                    : (_randomStreams.NextMovementBool()
                        ? EnemyCombatMovement.CircleLeft
                        : EnemyCombatMovement.CircleRight);
                _spacingCommitmentUntil = now + _actor.BehaviourProfile.SpacingCommitmentSeconds;
                return _committedSpacingMovement.Value;
            }

            if (!_actionSelector.IsWithinAnyMoveRange(_actor.Moveset.Moves, distance))
            {
                _committedSpacingMovement = null;
                return EnemyCombatMovement.Approach;
            }

            move = _actionSelector.Choose(
                _actor.Moveset.Moves,
                distance,
                angle,
                hasLineOfSight,
                null,
                false,
                now);
            if (move != null)
            {
                _committedSpacingMovement = null;
                return EnemyCombatMovement.Attack;
            }

            if (now < _spacingCommitmentUntil && _committedSpacingMovement.HasValue)
            {
                return _committedSpacingMovement.Value;
            }

            EnemyCombatMovement chosenSpacing;
            if (angle > FACING_ANGLE)
            {
                chosenSpacing = _randomStreams.NextMovementBool()
                    ? EnemyCombatMovement.CircleLeft
                    : EnemyCombatMovement.CircleRight;
            }
            else
            {
                chosenSpacing = _randomStreams.NextMovementBool()
                    ? EnemyCombatMovement.CircleLeft
                    : EnemyCombatMovement.Hold;
            }

            _committedSpacingMovement = chosenSpacing;
            _spacingCommitmentUntil = now + _actor.BehaviourProfile.SpacingCommitmentSeconds;
            return chosenSpacing;
        }

        private bool CanStartAttack(float now)
        {
            if (_actor.BehaviourProfile.MaximumAttackCount > 0
                && _startedAttackCount >= _actor.BehaviourProfile.MaximumAttackCount)
            {
                return false;
            }

            if (_defense.HasCriticalOpportunity
                || _defense.IsParryStunned
                || _defense.IsInCriticalState
                || _defense.IsInHitReaction
                || _defense.IsGuardBroken)
            {
                return false;
            }

            if (now < _postActionDecisionUntil)
            {
                return false;
            }

            if (_hasStartedAttack)
            {
                return true;
            }

            if (_firstAttackReadyTime <= 0f)
            {
                _firstAttackReadyTime = now + _randomStreams.TimingRange(
                    _actor.BehaviourProfile.FirstAttackHesitationMin,
                    _actor.BehaviourProfile.FirstAttackHesitationMax);
            }

            return now >= _firstAttackReadyTime;
        }

        private void CircleCombatTarget(
            Vector3 toTarget,
            EnemyCombatMovement movement)
        {
            Vector3 side = Vector3.Cross(Vector3.up, toTarget.normalized);
            if (movement == EnemyCombatMovement.CircleLeft)
            {
                side = -side;
            }

            _steering.MoveTo(BiasCombatDestinationTowardHome(
                _actor.transform.position
                + side * _actor.BehaviourProfile.StrafeDistance));
        }

        private Vector3 BiasCombatDestinationTowardHome(Vector3 destination)
        {
            float distanceFromHome = Vector3.Distance(
                _actor.transform.position,
                _actor.HomePosition);
            float softLeash = _actor.BehaviourProfile.SoftLeashDistance;
            float hardLeash = _actor.BehaviourProfile.HardLeashDistance;
            if (distanceFromHome <= softLeash || hardLeash <= softLeash)
            {
                return destination;
            }

            float homeBias = Mathf.InverseLerp(softLeash, hardLeash, distanceFromHome);
            return Vector3.Lerp(destination, _actor.HomePosition, homeBias);
        }

        private bool TryStartLadderTraversal(long targetEntityId, Vector3 targetPosition)
        {
            if (!_actor.BehaviourProfile.CanUseLadders)
            {
                return false;
            }

            if (_entityLocator.TryGetEntity(targetEntityId, out IEntity targetEntity)
                && targetEntity.TryGetComponent(out LadderClimber targetClimber)
                && targetClimber.IsAttached)
            {
                LadderEnd targetEntry = targetClimber.DistanceOnLadder < targetClimber.CurrentLadder.Length * 0.5f
                    ? LadderEnd.Bottom
                    : LadderEnd.Top;
                return TryReachLadderEntry(targetClimber.CurrentLadder, targetEntry);
            }

            if (!_ladderSystem.TryFindRoute(
                    _actor.transform.position,
                    targetPosition,
                    new NavMeshQueryFilter
                    {
                        agentTypeID = _actor.NavMeshAgent.agentTypeID,
                        areaMask = _actor.NavMeshAgent.areaMask
                    },
                    out LadderView ladder,
                    out LadderEnd entryEnd))
            {
                return false;
            }

            return TryReachLadderEntry(ladder, entryEnd);
        }

        private bool TryReachLadderEntry(LadderView ladder, LadderEnd entryEnd)
        {
            Transform entry = ladder.GetExit(entryEnd);
            NavMeshPath path = new();
            NavMeshQueryFilter filter = new()
            {
                agentTypeID = _actor.NavMeshAgent.agentTypeID,
                areaMask = _actor.NavMeshAgent.areaMask
            };
            if (!NavMesh.CalculatePath(_actor.transform.position, entry.position, filter, path)
                || path.status != NavMeshPathStatus.PathComplete)
            {
                return false;
            }

            if (!_motor.IsWithin(entry.position, _actor.BehaviourProfile.ArrivalDistance))
            {
                _steering.MoveTo(entry.position);
                return true;
            }

            _ladderClimber.AttachAsync(ladder, entryEnd, CancellationToken.None).Forget();
            return true;
        }
    }
}
