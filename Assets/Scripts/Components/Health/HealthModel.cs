using System;
using UnityEngine;
using SoulsLike.Gameplay.Characters;

namespace SoulsLike.Gameplay.Combat
{
    public class HealthModel : SoulsLike.Core.Model, IHealthData
    {
        public event Action<HealthStats> OnStatsChanged;
        public event Action<DamageResult> OnDamageApplied;
        public event Action<long> OnDied;//todo: why we have fucking long type here . id must not be there or converted to readable enum 
        private long _lastDamageSourceEntityId;

        public float MaxHealth { get; }
        public float StartingHealth { get; }
        public float MaxFocus { get; }
        public float StartingFocus { get; }
        public float MaxStamina { get; }
        public float StartingStamina { get; }
        public float StaminaRecoveryPerSecond { get; }
        public float StaminaRecoveryDelaySeconds { get; }
        public float GuardStaminaRecoveryMultiplier { get; }
        public bool CanDie { get; }
        public float InvulnerableOnSpawnSeconds { get; }
        public HealthStats Stats { get; private set; }

        public HealthModel(IHealthData healthData)
        {
            MaxHealth = Mathf.Max(1f, healthData.MaxHealth);
            StartingHealth = Mathf.Clamp(healthData.StartingHealth, 0f, MaxHealth);
            MaxFocus = Mathf.Max(1f, healthData.MaxFocus);
            StartingFocus = Mathf.Clamp(healthData.StartingFocus, 0f, MaxFocus);
            MaxStamina = Mathf.Max(1f, healthData.MaxStamina);
            StartingStamina = Mathf.Clamp(healthData.StartingStamina, 0f, MaxStamina);
            StaminaRecoveryPerSecond = Mathf.Max(0f, healthData.StaminaRecoveryPerSecond);
            StaminaRecoveryDelaySeconds = Mathf.Max(0f, healthData.StaminaRecoveryDelaySeconds);
            GuardStaminaRecoveryMultiplier = Mathf.Clamp01(healthData.GuardStaminaRecoveryMultiplier);
            CanDie = healthData.CanDie;
            InvulnerableOnSpawnSeconds = Mathf.Max(0f, healthData.InvulnerableOnSpawnSeconds);

            Stats = new HealthStats
            {
                CurrentHealth = StartingHealth,
                MaxHealth = MaxHealth,
                CurrentFocus = StartingFocus,
                MaxFocus = MaxFocus,
                CurrentStamina = StartingStamina,
                MaxStamina = MaxStamina,
                IsAlive = StartingHealth > 0f
            };
        }

        public void ApplyStats(HealthStats stats)
        {
            Stats = stats;
            OnStatsChanged?.Invoke(Stats);
        }

        public void NotifyDamageApplied(DamageResult result)
        {
            _lastDamageSourceEntityId = result.SourceEntityId;
            OnDamageApplied?.Invoke(result);
        }

        public void SetDamageSource(long sourceEntityId)
        {
            _lastDamageSourceEntityId = sourceEntityId;
        }

        public void NotifyDeath()
        {
            OnDied?.Invoke(_lastDamageSourceEntityId);
        }
    }
}
