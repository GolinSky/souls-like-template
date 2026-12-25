using UnityEngine;
using SoulsLike.Gameplay.Combat;

namespace SoulsLike.Gameplay.Entities
{
    public sealed class ResolveMeleeHitCommand : EntityCommand
    {
        private readonly Entity _target;
        private readonly IEntityLocator _entityLocator;
        private readonly IHealthComponent _health;
        private readonly CombatDefenseComponent _defense;

        public ResolveMeleeHitCommand(
            Entity target,
            IEntityLocator entityLocator,
            IHealthComponent health,
            CombatDefenseComponent defense)
            : base(target)
        {
            _target = target;
            _entityLocator = entityLocator;
            _health = health;
            _defense = defense;
        }

        public MeleeHitResult Execute(in MeleeHitRequest request)
        {
            HitDirection direction = ResolveDirection(request.AttackerPosition);

            if (!_entityLocator.TryGetEntity(request.AttackerEntityId, out IEntity attacker)
                || attacker.Id == _target.Id
                || attacker.EntityType == _target.EntityType
                || !attacker.TryGetComponent(out ApplyDamageCommand attackerApplyDamage)
                || !attackerApplyDamage.Stats.IsAlive
                || !_health.Stats.IsAlive
                || _defense.IsInCriticalState
                || _defense.IsInHitReaction
                || _defense.IsParryStunned)
            {
                return new MeleeHitResult(MeleeHitResultType.Ignored, direction);
            }

            if (request.Attack.CanBeParried && _defense.IsParryWindowActive)
            {
                if (attacker.TryGetComponent(out CombatDefenseComponent attackerDefense))
                {
                    attackerDefense.SetParryStunned(true);
                    attackerDefense.SetCriticalOpportunity(true);
                }

                return Publish(new MeleeHitResult(MeleeHitResultType.Parried, direction));
            }

            if (_health.IsInvulnerable)
            {
                return Publish(new MeleeHitResult(MeleeHitResultType.Invulnerable, direction));
            }

            if (request.Attack.CanBeBlocked
                && _defense.IsBlocking
                && _defense.IsWithinGuardAngle(request.AttackerPosition))
            {
                _health.ConsumeStamina(request.Attack.GuardDamage);
                MeleeHitResultType guardType = _health.Stats.CurrentStamina <= 0f
                    ? MeleeHitResultType.GuardBroken
                    : MeleeHitResultType.Blocked;
                if (guardType == MeleeHitResultType.GuardBroken)
                {
                    _defense.BeginGuardBreak();
                }

                return Publish(new MeleeHitResult(guardType, direction));
            }

            DamageResult damage = _health.ApplyDamage(new DamageRequest
            {
                SourceEntityId = request.AttackerEntityId,
                Amount = request.Attack.HealthDamage
            });
            if (damage.Killed)
            {
                return Publish(new MeleeHitResult(MeleeHitResultType.Killed, direction));
            }

            if (_defense.TryApplyStanceDamage(request.Attack.StanceDamage))
            {
                return Publish(new MeleeHitResult(MeleeHitResultType.StanceBroken, direction));
            }

            if (_defense.ApplyPoiseDamage(request.Attack.PoiseDamage))
            {
                return Publish(new MeleeHitResult(MeleeHitResultType.PoiseStaggered, direction));
            }

            MeleeHitResultType hitType = direction == HitDirection.Back
                ? MeleeHitResultType.HitFromBack
                : MeleeHitResultType.Hit;
            return Publish(new MeleeHitResult(hitType, direction));
        }

        private MeleeHitResult Publish(in MeleeHitResult result)
        {
            _defense.PublishHitResolved(result);
            return result;
        }

        private HitDirection ResolveDirection(Vector3 attackerPosition)
        {
            Vector3 localAttackerPosition = _defense.transform.InverseTransformPoint(
                attackerPosition);
            if (Mathf.Abs(localAttackerPosition.z) >= Mathf.Abs(localAttackerPosition.x))
            {
                return localAttackerPosition.z >= 0f
                    ? HitDirection.Front
                    : HitDirection.Back;
            }

            return localAttackerPosition.x >= 0f
                ? HitDirection.Right
                : HitDirection.Left;
        }
    }
}
