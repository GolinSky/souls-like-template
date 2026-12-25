using Prospector.Utility.Timer;
using UnityEngine;

namespace SoulsLike.Entities.Combat
{
    /// <summary>Owns mutable combat-defense meters, gates, and recovery timers.</summary>
    public sealed class CombatDefenseModel : Model.Model
    {
        private readonly CombatDefenseData _data;
        private readonly ITimer _poiseRecoveryDelayTimer;
        private readonly ITimer _guardBreakTimer;
        private readonly ITimer _criticalOpportunityTimer;
        private float _recoveryCurrentTime;
        private float _criticalOpportunityCurrentTime;
        private bool _isHyperArmorActive;
        private float _hyperArmorPoiseBonus;
        private bool _canBeInterrupted = true;

        public bool IsBlocking { get; private set; }
        public bool IsParryWindowActive { get; private set; }
        public bool IsGuardBroken => _guardBreakTimer.TimeLeft > 0f;
        public bool IsInHitReaction { get; private set; }
        public bool IsInCriticalState { get; private set; }
        public bool HasCriticalOpportunity { get; private set; }
        public bool IsParryStunned { get; private set; }
        public float CurrentPoise { get; private set; }
        public float CurrentStance { get; private set; }
        public float GuardBreakRemaining => _guardBreakTimer.TimeLeft;
        public float PoiseRecoveryDelayRemaining => _poiseRecoveryDelayTimer.TimeLeft;
        public float CriticalOpportunityRemaining => _criticalOpportunityTimer.TimeLeft;
        public float GuardAngle => _data.GuardAngle;

        private bool CanBlock => !IsGuardBroken
            && !HasCriticalOpportunity
            && !IsParryStunned
            && !IsInCriticalState
            && !IsInHitReaction;

        public CombatDefenseModel(CombatDefenseData data)
        {
            _data = data;
            _poiseRecoveryDelayTimer = TimerFactory.ConstructTimer(
                data.PoiseRecoveryDelaySeconds,
                () => _recoveryCurrentTime);
            _guardBreakTimer = TimerFactory.ConstructTimer(
                data.GuardBreakDurationSeconds,
                () => _recoveryCurrentTime);
            _criticalOpportunityTimer = TimerFactory.ConstructTimer(
                data.CriticalOpportunityDurationSeconds,
                () => _criticalOpportunityCurrentTime);
            CurrentPoise = data.MaxPoise;
            CurrentStance = data.MaxStance;
        }

        public void SetBlockRequested(bool isRequested)
        {
            IsBlocking = isRequested && CanBlock;
        }

        public void SetParryWindowActive(bool isActive)
        {
            IsParryWindowActive = isActive;
        }

        public void SetHyperArmor(
            bool isActive,
            float poiseBonus = 0f,
            bool canBeInterrupted = true)
        {
            _isHyperArmorActive = isActive;
            _hyperArmorPoiseBonus = isActive ? Mathf.Max(0f, poiseBonus) : 0f;
            _canBeInterrupted = !isActive || canBeInterrupted;
        }

        public void SetHitReaction(bool isActive)
        {
            IsInHitReaction = isActive;
            if (isActive)
            {
                IsBlocking = false;
            }
        }

        public void SetCriticalState(bool isActive)
        {
            IsInCriticalState = isActive;
            if (isActive)
            {
                IsBlocking = false;
            }
        }

        public void SetCriticalOpportunity(bool isActive)
        {
            HasCriticalOpportunity = isActive;
            if (isActive)
            {
                _criticalOpportunityTimer.Start();
                IsBlocking = false;
                return;
            }

            _criticalOpportunityTimer.Reset();
        }

        public void SetParryStunned(bool isStunned)
        {
            IsParryStunned = isStunned;
            if (isStunned)
            {
                IsBlocking = false;
            }
        }

        public void BeginGuardBreak()
        {
            _guardBreakTimer.Start();
            IsBlocking = false;
            SetCriticalOpportunity(true);
        }

        public bool TryApplyStanceDamage(float damage)
        {
            if (damage <= 0f || _data.MaxStance <= 0f)
            {
                return false;
            }

            CurrentStance = Mathf.Max(0f, CurrentStance - damage);
            if (CurrentStance > 0f)
            {
                return false;
            }

            SetCriticalOpportunity(true);
            return true;
        }

        public bool ApplyPoiseDamage(float damage)
        {
            if (damage <= 0f || _data.MaxPoise <= 0f || !_canBeInterrupted)
            {
                return false;
            }

            float effectivePoise = CurrentPoise;
            if (_isHyperArmorActive)
            {
                effectivePoise += _hyperArmorPoiseBonus;
            }

            if (damage < effectivePoise)
            {
                CurrentPoise = Mathf.Max(0f, CurrentPoise - damage);
                _poiseRecoveryDelayTimer.Start();
                return false;
            }

            CurrentPoise = _data.MaxPoise;
            _poiseRecoveryDelayTimer.Start();
            return true;
        }

        public void TickRecovery(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            bool poiseDelayWasActive = _poiseRecoveryDelayTimer.TimeLeft > 0f;
            _recoveryCurrentTime += deltaTime;

            if (HasCriticalOpportunity && !IsInCriticalState)
            {
                _criticalOpportunityCurrentTime += deltaTime;
                if (_criticalOpportunityTimer.IsComplete)
                {
                    ResetStance();
                }
            }

            if (_data.StanceRecoveryPerSecond > 0f && !HasCriticalOpportunity)
            {
                CurrentStance = Mathf.Min(
                    _data.MaxStance,
                    CurrentStance + _data.StanceRecoveryPerSecond * deltaTime);
            }

            if (poiseDelayWasActive)
            {
                return;
            }

            if (_data.PoiseRecoveryPerSecond > 0f)
            {
                CurrentPoise = Mathf.Min(
                    _data.MaxPoise,
                    CurrentPoise + _data.PoiseRecoveryPerSecond * deltaTime);
            }
        }

        public void ResetStance()
        {
            CurrentStance = _data.MaxStance;
            HasCriticalOpportunity = false;
            _criticalOpportunityTimer.Reset();
            _guardBreakTimer.Reset();
        }
    }
}
