using System;
using SoulsLike.Entities.BaseEntity;
using SoulsLike.Entities.Character.Components;
using SoulsLike.Entities.Character.Components.Health;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SoulsLike.Entities.Combat
{
    public sealed class CombatDefenseComponent : BaseComponent<CombatDefenseModel>, IEntityComponent, IInitializable, IDisposable
    {
        public event Action<MeleeHitResult> OnHitResolved;

        [SerializeField] private CombatDefenseData data;

        private Entity _entity;
        private IHealthComponent _health;

        public CombatDefenseData Data => data;
        public bool IsBlocking => Model.IsBlocking;
        public bool IsParryWindowActive => Model.IsParryWindowActive;
        public bool IsGuardBroken => Model.IsGuardBroken;
        public bool IsInHitReaction => Model.IsInHitReaction;
        public bool IsInCriticalState => Model.IsInCriticalState;
        public bool HasCriticalOpportunity => Model.HasCriticalOpportunity;
        public bool IsParryStunned => Model.IsParryStunned;
        public float CurrentPoise => Model.CurrentPoise;

        // The adapter health gate keeps the model independent and prevents dead actors from advancing recovery.
        [Inject]
        public void Construct(Entity entity, IHealthComponent health)
        {
            _entity = entity;
            _health = health;
        }

        public void Initialize()
        {
            _entity.RegisterComponent(this);//todo: can we inject CombatDefenseComponent while building binding in vcontainer layer
                //todo: this gives more modularity for reusing this component for test
        }

        public void Dispose()
        {
            _entity.UnRegisterComponent(this);
        }

        public void SetBlockRequested(bool isRequested)
        {
            Model.SetBlockRequested(isRequested);
        }

        public void SetParryWindowActive(bool isActive)
        {
            Model.SetParryWindowActive(isActive);
        }

        public void SetHyperArmor(
            bool isActive,
            float poiseBonus = 0f,
            bool canBeInterrupted = true)
        {
            Model.SetHyperArmor(isActive, poiseBonus, canBeInterrupted);
        }

        public void SetHitReaction(bool isActive)
        {
            Model.SetHitReaction(isActive);
        }

        public void SetCriticalState(bool isActive)
        {
            Model.SetCriticalState(isActive);
        }

        public void SetCriticalOpportunity(bool isActive)
        {
            Model.SetCriticalOpportunity(isActive);
        }

        public void SetParryStunned(bool isStunned)
        {
            Model.SetParryStunned(isStunned);
        }

        public void BeginGuardBreak()
        {
            Model.BeginGuardBreak();
        }

        public bool IsWithinGuardAngle(Vector3 attackerPosition)
        {
            const float HALF_GUARD_ANGLE = 0.5f;
            Vector3 toAttacker = attackerPosition - transform.position;
            toAttacker.y = 0f;
            if (toAttacker.sqrMagnitude <= 0f)
            {
                return true;
            }

            return Vector3.Angle(transform.forward, toAttacker) <= Model.GuardAngle * HALF_GUARD_ANGLE;
        }

        public bool TryApplyStanceDamage(float damage)
        {
            return Model.TryApplyStanceDamage(damage);
        }

        public bool ApplyPoiseDamage(float damage)
        {
            return Model.ApplyPoiseDamage(damage);
        }

        public void TickRecovery(float deltaTime)
        {
            Debug.Assert(deltaTime >= 0f, "Combat defense recovery requires a nonnegative delta time.");
            // A paused simulation reports zero delta time, so recovery does not advance.
            if (deltaTime <= 0f)
            {
                return;
            }

            if (!_health.Stats.IsAlive)
            {
                return;
            }

            Model.TickRecovery(deltaTime);
        }

        public void ResetStance()
        {
            Model.ResetStance();
        }

        //todo: strange logic here - why this class contains this event action unless it hides ResolveMeleeHitCommand
        public void PublishHitResolved(in MeleeHitResult result)
        {
            OnHitResolved?.Invoke(result);
        }
    }
}
