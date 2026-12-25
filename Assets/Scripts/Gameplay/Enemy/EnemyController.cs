using System;
using UnityEngine;
using SoulsLike.Core;
using SoulsLike.Gameplay.Combat;
using SoulsLike.Gameplay.Entities;
using SoulsLike.Gameplay.World;
using VContainer.Unity;

namespace SoulsLike.Gameplay.Enemy
{
    /// <summary>Ticks one enemy and decides which goal it follows. The combat, search and patrol goals do their own work.</summary>
    public sealed class EnemyController :
        IInitializable,
        ITickable,
        IGameStateObserver,
        IDisposable
    {
        private readonly EnemyActor _actor;
        private readonly EnemyNavigationMotor _motor;
        private readonly EnemySteering _steering;
        private readonly EnemyActionExecutor _executor;
        private readonly EnemyPerception _perception;
        private readonly EnemyRandomStreams _randomStreams;
        private readonly EnemyGroupCoordinator _groupCoordinator;
        private readonly EnemyCombatGoal _combatGoal;
        private readonly EnemySearchGoal _searchGoal;
        private readonly EnemyPatrolGoal _patrolGoal;
        private readonly HealthModel _healthModel;
        private readonly CombatDefenseComponent _defense;
        private readonly IGameStateNotifier _gameStateNotifier;
        private readonly ICombatStateNotifier _combatStateNotifier;
        private readonly LadderClimber _ladderClimber;
        private readonly IEntityLocator _entityLocator;
        private readonly IGameplayClock _clock;

        private GameState _gameState;
        private float _nextDecisionTime;
        private float _reactionReadyTime;
        private long? _reactionTargetEntityId;
        private bool _deathAnimationStarted;
        private bool _despawned;

        public EnemyController(
            EnemyActor actor,
            EnemyNavigationMotor motor,
            EnemySteering steering,
            EnemyActionExecutor executor,
            EnemyPerception perception,
            EnemyRandomStreams randomStreams,
            EnemyGroupCoordinator groupCoordinator,
            EnemyCombatGoal combatGoal,
            EnemySearchGoal searchGoal,
            EnemyPatrolGoal patrolGoal,
            HealthModel healthModel,
            CombatDefenseComponent defense,
            IGameStateNotifier gameStateNotifier,
            ICombatStateNotifier combatStateNotifier,
            LadderClimber ladderClimber,
            IEntityLocator entityLocator,
            IGameplayClock clock)
        {
            _actor = actor;
            _motor = motor;
            _steering = steering;
            _executor = executor;
            _perception = perception;
            _randomStreams = randomStreams;
            _groupCoordinator = groupCoordinator;
            _combatGoal = combatGoal;
            _searchGoal = searchGoal;
            _patrolGoal = patrolGoal;
            _healthModel = healthModel;
            _defense = defense;
            _gameStateNotifier = gameStateNotifier;
            _combatStateNotifier = combatStateNotifier;
            _ladderClimber = ladderClimber;
            _entityLocator = entityLocator;
            _clock = clock;
        }

        public EnemyGoal Goal { get; private set; }

        public void Initialize()
        {
            _gameStateNotifier.RegisterObserver(this);
            _healthModel.OnDamageApplied += OnDamageApplied;
            _healthModel.OnDied += OnDied;
            _executor.ActionStarted += _combatGoal.OnActionStarted;
            _executor.ActionCompleted += _combatGoal.OnActionCompleted;
            _executor.Interrupted += _combatGoal.OnActionInterrupted;
            _groupCoordinator.Register(_actor, this);
            Goal = _actor.BehaviourProfile.ActivationMode == EnemyActivationMode.Immediate
                ? _actor.HasPatrolPositions
                    ? EnemyGoal.Patrol
                    : EnemyGoal.Idle
                : EnemyGoal.Dormant;
            OnGameStateChanged(_gameStateNotifier.CurrentGameState);
        }

        public void Dispose()
        {
            if (IsAggroGoal(Goal))
            {
                _combatStateNotifier.ReportEnemyAggroEnded(_actor.Entity.Id);
            }

            _gameStateNotifier.UnregisterObserver(this);
            _healthModel.OnDamageApplied -= OnDamageApplied;
            _healthModel.OnDied -= OnDied;
            _executor.ActionStarted -= _combatGoal.OnActionStarted;
            _executor.ActionCompleted -= _combatGoal.OnActionCompleted;
            _executor.Interrupted -= _combatGoal.OnActionInterrupted;
            _groupCoordinator.ReleasePressureSlot(_actor);
            _groupCoordinator.Unregister(_actor);
        }

        public void OnGameStateChanged(GameState newState)
        {
            _gameState = newState;
            if (newState == GameState.OnGraceSit)
            {
                _motor.Stop();
            }
        }

        private void ActivateDormant()
        {
            if (Goal == EnemyGoal.Dormant)
            {
                EnterGoal(_actor.HasPatrolPositions
                    ? EnemyGoal.Patrol
                    : EnemyGoal.Idle);
            }
        }

        public void ActivateFromTrigger()
        {
            if (_actor.BehaviourProfile.ActivationMode == EnemyActivationMode.Triggered)
            {
                ActivateDormant();
            }
        }

        public void Tick()
        {
            if (_gameState == GameState.OnGraceSit)
            {
                return;
            }

            if (Goal == EnemyGoal.Dead)
            {
                TickDeath();
                return;
            }

            if (Goal == EnemyGoal.Dormant)
            {
                TickDormant(_clock.Now);
                return;
            }

            float deltaTime = Time.deltaTime;
            if (_ladderClimber.IsBusy)
            {
                if (_perception.TryGetRecentMemory(_clock.Now, out EnemyMemory ladderTarget)
                    && ladderTarget.EntityId.HasValue
                    && _entityLocator.TryGetEntity(ladderTarget.EntityId.Value, out IEntity targetEntity)
                    && targetEntity.TryGetComponent(out TargetingCommand targeting))
                {
                    _ladderClimber.TickEnemy(targeting.Read().Position, deltaTime);
                }
                else if (_ladderClimber.IsAttached)
                {
                    _ladderClimber.ForceDetach(
                        _ladderClimber.DistanceOnLadder >= _ladderClimber.CurrentLadder.Length * 0.5f
                            ? LadderDetachReason.ExitTop
                            : LadderDetachReason.ExitBottom);
                }

                return;
            }
            _defense.TickRecovery(deltaTime);
            float now = _clock.Now;
            if (_defense.IsInCriticalState
                || _defense.HasCriticalOpportunity
                || _defense.IsParryStunned
                || _defense.IsGuardBroken)
            {
                _motor.Stop();
                _executor.SetLocomotion(Vector3.zero);
                return;
            }

            if (Goal != EnemyGoal.ReturnHome && IsBeyondHardLeash())
            {
                BeginReturnHome();
                return;
            }

            if (_executor.Mode == EnemyExecutionMode.Action)
            {
                _motor.Tick(deltaTime, Goal != EnemyGoal.Combat);
                _executor.SetLocomotion(_motor.LocalVelocity);
                _executor.Tick(now);
                if (_executor.Mode != EnemyExecutionMode.Action)
                {
                    return;
                }

                if (!_combatGoal.TickCommittedAction(now, deltaTime))
                {
                    BeginSearch(now);
                }

                return;
            }

            if (_executor.IsTurnRunning)
            {
                _motor.Stop();
                _executor.SetLocomotion(Vector3.zero);
                _executor.Tick(now);
                return;
            }

            if (_executor.BlocksDecisions)
            {
                _motor.Stop();
                _executor.SetLocomotion(Vector3.zero);
                return;
            }

            _motor.Tick(deltaTime, Goal != EnemyGoal.Combat);
            _executor.SetLocomotion(_motor.LocalVelocity);

            TickContinuousGoal(now, deltaTime);
            if (_executor.IsTurnRunning)
            {
                return;
            }

            if (now < _nextDecisionTime)
            {
                return;
            }

            _nextDecisionTime = GetNextDecisionTime(now);
            Decide(now);
        }

        private void TickDormant(float now)
        {
            _motor.Stop();
            _executor.SetLocomotion(Vector3.zero);
            if (_actor.BehaviourProfile.ActivationMode != EnemyActivationMode.Perception
                || now < _nextDecisionTime)
            {
                return;
            }

            _nextDecisionTime = GetNextDecisionTime(now);
            if (_perception.TryObserve(
                    _actor.transform.position,
                    _actor.transform.forward,
                    _actor.BehaviourProfile,
                    now,
                    out TargetObservation observation))
            {
                BeginReaction(observation.EntityId, now);
                ActivateDormant();
            }
        }

        private void Decide(float now)
        {
            if (Goal == EnemyGoal.ReturnHome)
            {
                _steering.MoveTo(_actor.HomePosition);
                return;
            }

            bool observed = _perception.TryObserve(
                _actor.transform.position,
                _actor.transform.forward,
                _actor.BehaviourProfile,
                now,
                out TargetObservation target);

            if (observed)
            {
                _groupCoordinator.BroadcastAllyAlert(
                    _actor,
                    target.Position,
                    now);
                BeginReaction(target.EntityId, now);
                if (now < _reactionReadyTime)
                {
                    EnterGoal(EnemyGoal.Investigate);
                    _motor.Stop();
                    _steering.Face(target.Position, 360f, Time.deltaTime);
                    return;
                }

                EnterGoal(EnemyGoal.Combat);
                _combatGoal.Decide(target.EntityId, target.Position, target.LockPoint, true, now);
                return;
            }

            if (_perception.TryGetRecentMemory(
                    now,
                    out EnemyMemory memory))
            {
                if (!_perception.IsRememberedTargetAlive())
                {
                    _perception.ClearMemory();
                }
                else if (memory.StimulusType == EnemyStimulusType.Damage)
                {
                    if (!memory.EntityId.HasValue)
                    {
                        BeginInvestigate(memory);
                        return;
                    }

                    BeginReaction(memory.EntityId.Value, now);
                    if (now < _reactionReadyTime)
                    {
                        EnterGoal(EnemyGoal.Investigate);
                        _motor.Stop();
                        _steering.Face(memory.LastKnownPosition, 360f, Time.deltaTime);
                        return;
                    }

                    EnterGoal(EnemyGoal.Combat);
                    _combatGoal.Decide(
                        memory.EntityId.Value,
                        memory.LastKnownPosition,
                        memory.LastKnownLockPoint,
                        false,
                        now);
                    return;
                }
                else
                {
                    BeginInvestigate(memory);
                    return;
                }
            }

            if (Goal == EnemyGoal.Search)
            {
                return;
            }

            if (_perception.TryGetRecentMemory(
                    now,
                    out memory))
            {
                BeginInvestigate(memory);
                return;
            }

            if (Goal is EnemyGoal.Combat or EnemyGoal.Investigate)
            {
                BeginSearch(now);
                return;
            }

            if (IsBeyondSoftLeash())
            {
                BeginReturnHome();
                return;
            }

            if (Goal is EnemyGoal.Idle or EnemyGoal.Patrol)
            {
                EnterGoal(_actor.HasPatrolPositions
                    ? EnemyGoal.Patrol
                    : EnemyGoal.Idle);
                _patrolGoal.Decide(now);
            }
        }

        private void TickContinuousGoal(float now, float deltaTime)
        {
            switch (Goal)
            {
                case EnemyGoal.Combat:
                    _combatGoal.Tick(now, deltaTime);
                    break;
                case EnemyGoal.Investigate:
                    if (!_perception.TryGetRecentMemory(now, out EnemyMemory memory))
                    {
                        BeginReturnHome();
                    }
                    else if (_motor.IsWithin(
                        memory.LastKnownPosition,
                        _actor.BehaviourProfile.ArrivalDistance))
                    {
                        BeginSearch(now);
                    }
                    else
                    {
                        _steering.Face(memory.LastKnownPosition, 360f, deltaTime);
                        _steering.MoveTo(memory.LastKnownPosition);
                    }
                    break;
                case EnemyGoal.Search:
                    if (!_searchGoal.Tick(now, deltaTime))
                    {
                        BeginReturnHome();
                    }
                    break;
                case EnemyGoal.ReturnHome:
                    if (_motor.IsWithin(
                        _actor.HomePosition,
                        _actor.BehaviourProfile.ReturnHomeDistance))
                    {
                        _motor.Stop();
                        _perception.ClearMemory();
                        _reactionTargetEntityId = null;
                        EnterGoal(_actor.HasPatrolPositions
                            ? EnemyGoal.Patrol
                            : EnemyGoal.Idle);
                    }
                    break;
            }
        }

        private void BeginInvestigate(in EnemyMemory memory)
        {
            EnterGoal(EnemyGoal.Investigate);
            _steering.MoveTo(memory.LastKnownPosition);
        }

        private void BeginSearch(float now)
        {
            if (!_perception.TryGetRecentMemory(now, out EnemyMemory memory))
            {
                BeginReturnHome();
                return;
            }

            _searchGoal.SearchAround(memory);
            EnterGoal(EnemyGoal.Search);
        }

        private void BeginReturnHome()
        {
            if (_executor.Mode == EnemyExecutionMode.Action)
            {
                _executor.Interrupt(EnemyInterruptReason.LostTarget);
            }

            _motor.Stop();
            _motor.ResetSpeed();
            _groupCoordinator.ReleasePressureSlot(_actor);
            EnterGoal(EnemyGoal.ReturnHome);
            _steering.MoveTo(_actor.HomePosition);
        }

        private void BeginReaction(long targetEntityId, float now)
        {
            if (_reactionTargetEntityId == targetEntityId)
            {
                return;
            }

            _reactionTargetEntityId = targetEntityId;
            _reactionReadyTime = now + _randomStreams.TimingRange(
                _actor.BehaviourProfile.ReactionDelayMin,
                _actor.BehaviourProfile.ReactionDelayMax);
        }

        private float GetNextDecisionTime(float now) =>
            now + _actor.BehaviourProfile.DecisionInterval
            + _randomStreams.TimingRange(
                0f,
                _actor.BehaviourProfile.DecisionJitterSeconds);

        private void EnterGoal(EnemyGoal goal)
        {
            if (Goal == goal)
            {
                return;
            }

            EnemyGoal previousGoal = Goal;
            Goal = goal;
            ReportCombatState(previousGoal, goal);
            if (goal == EnemyGoal.Combat)
            {
                _combatGoal.Enter();
            }
            else
            {
                _combatGoal.ClearSpacing();
                _motor.ResetSpeed();
            }

            if (goal == EnemyGoal.Search)
            {
                _searchGoal.Enter(_clock.Now);
            }
        }

        private void ReportCombatState(EnemyGoal previousGoal, EnemyGoal goal)
        {
            bool wasAggro = IsAggroGoal(previousGoal);
            bool isAggro = IsAggroGoal(goal);
            if (wasAggro == isAggro)
            {
                return;
            }

            if (isAggro)
            {
                _combatStateNotifier.ReportEnemyAggroStarted(_actor.Entity.Id);
                return;
            }

            _combatStateNotifier.ReportEnemyAggroEnded(_actor.Entity.Id);
        }

        private static bool IsAggroGoal(EnemyGoal goal) =>
            goal is EnemyGoal.Investigate
                or EnemyGoal.Combat;

        private bool IsBeyondHardLeash() =>
            (_actor.transform.position - _actor.HomePosition).sqrMagnitude
            > _actor.BehaviourProfile.HardLeashDistance
            * _actor.BehaviourProfile.HardLeashDistance;

        private bool IsBeyondSoftLeash() =>
            (_actor.transform.position - _actor.HomePosition).sqrMagnitude
            > _actor.BehaviourProfile.SoftLeashDistance
            * _actor.BehaviourProfile.SoftLeashDistance;

        private void OnDamageApplied(DamageResult damage)
        {
            if (damage.HealthDamageAmount <= 0f)
            {
                return;
            }

            float now = _clock.Now;
            if (!_perception.RegisterDamageStimulus(
                    damage.SourceEntityId,
                    _actor.BehaviourProfile,
                    now))
            {
                return;
            }

            _groupCoordinator.BroadcastAllyAlert(
                _actor,
                _perception.Memory.Value.LastKnownPosition,
                now);

            if (_perception.Memory.Value.EntityId.HasValue)
            {
                BeginReaction(_perception.Memory.Value.EntityId.Value, now);
            }
            if (Goal == EnemyGoal.Dormant)
            {
                ActivateDormant();
            }
        }

        private void OnDied(long sourceEntityId)
        {
            _ladderClimber.ForceDetach(LadderDetachReason.Death);
            EnterGoal(EnemyGoal.Dead);
            _motor.Stop();
            if (_executor.IsCriticalVictimRunning && _executor.IsCriticalVictimLethal)
            {
                _deathAnimationStarted = true;
                return;
            }

            _executor.Interrupt(EnemyInterruptReason.Death);
        }

        public void ReceiveAllyAlert(Vector3 position, long sourceEntityId, float now)
        {
            if (_actor.BehaviourProfile.ActivationMode == EnemyActivationMode.Triggered
                || !_perception.RegisterAllyAlertStimulus(
                    position,
                    1f,
                    sourceEntityId,
                    _actor.BehaviourProfile,
                    now))
            {
                return;
            }

            if (Goal == EnemyGoal.Dormant)
            {
                ActivateDormant();
            }

            if (Goal != EnemyGoal.Dead
                && _perception.TryGetRecentMemory(now, out EnemyMemory memory))
            {
                BeginInvestigate(memory);
            }
        }

        private void TickDeath()
        {
            if (_executor.IsCriticalVictimRunning)
            {
                return;
            }

            if (!_deathAnimationStarted)
            {
                _deathAnimationStarted = true;
                _executor.PlayDeath();
                return;
            }

            if (!_despawned && _executor.Mode != EnemyExecutionMode.Death)
            {
                _despawned = true;
                _actor.Despawn();
            }
        }
    }
}
