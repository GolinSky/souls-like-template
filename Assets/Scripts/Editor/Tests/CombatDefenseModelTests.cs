using NUnit.Framework;
using Prospector.Utility.Timer;
using SoulsLike.Entities.Combat;
using UnityEngine;

namespace SoulsLike.Editor.Tests.Combat
{
    /// <summary>Verifies combat-defense meter and timer behavior without scene objects.</summary>
    public sealed class CombatDefenseModelTests
    {
        [Test]
        public void TickRecovery_PoiseDelayBlocksPoiseButNotStance()
        {
            CombatDefenseModel model = CreateModel(out CombatDefenseData data);
            try
            {
                model.TryApplyStanceDamage(30f);
                model.ApplyPoiseDamage(40f);

                model.TickRecovery(0.5f);

                Assert.That(model.CurrentPoise, Is.EqualTo(60f));
                Assert.That(model.CurrentStance, Is.EqualTo(75f));
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void TickRecovery_PoiseRecoveryStartsOnTheTickAfterDelayExpires()
        {
            CombatDefenseModel model = CreateModel(out CombatDefenseData data);
            try
            {
                model.ApplyPoiseDamage(40f);

                model.TickRecovery(1f);
                Assert.That(model.CurrentPoise, Is.EqualTo(60f));

                model.TickRecovery(0.5f);
                Assert.That(model.CurrentPoise, Is.EqualTo(72.5f));
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void TickRecovery_CriticalOpportunitySuppressesStanceRecovery()
        {
            CombatDefenseModel model = CreateModel(out CombatDefenseData data);
            try
            {
                model.TryApplyStanceDamage(100f);

                model.TickRecovery(0.5f);

                Assert.That(model.CurrentStance, Is.Zero);
                Assert.That(model.HasCriticalOpportunity, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void ApplyPoiseDamage_ZeroDamage_DoesNotChangePoiseOrRecoveryDelay()
        {
            CombatDefenseModel model = CreateModel(out CombatDefenseData data);
            try
            {
                bool staggered = model.ApplyPoiseDamage(0f);

                Assert.That(staggered, Is.False);
                Assert.That(model.CurrentPoise, Is.EqualTo(100f));
                Assert.That(model.PoiseRecoveryDelayRemaining, Is.Zero);
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void TryApplyStanceDamage_ZeroDamage_DoesNotChangeStanceOrCriticalOpportunity()
        {
            CombatDefenseModel model = CreateModel(out CombatDefenseData data);
            try
            {
                model.TryApplyStanceDamage(100f);
                model.SetCriticalOpportunity(false);

                bool stanceBroken = model.TryApplyStanceDamage(0f);

                Assert.That(stanceBroken, Is.False);
                Assert.That(model.CurrentStance, Is.Zero);
                Assert.That(model.HasCriticalOpportunity, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void ApplyPoiseDamage_PositiveDamage_ReducesPoiseAndStartsRecoveryDelay()
        {
            CombatDefenseModel model = CreateModel(out CombatDefenseData data);
            try
            {
                bool staggered = model.ApplyPoiseDamage(10f);

                Assert.That(staggered, Is.False);
                Assert.That(model.CurrentPoise, Is.EqualTo(90f));
                Assert.That(model.PoiseRecoveryDelayRemaining, Is.GreaterThan(0f));
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void TickRecovery_CriticalOpportunityPausesAndResumes()
        {
            CombatDefenseModel model = CreateModel(out CombatDefenseData data);
            try
            {
                model.TryApplyStanceDamage(100f);
                model.TickRecovery(1f);

                model.SetCriticalState(true);
                model.TickRecovery(10f);

                Assert.That(model.HasCriticalOpportunity, Is.True);
                Assert.That(model.CriticalOpportunityRemaining, Is.EqualTo(1f));

                model.SetCriticalState(false);
                model.TickRecovery(1f);

                Assert.That(model.HasCriticalOpportunity, Is.False);
                Assert.That(model.CurrentStance, Is.EqualTo(100f));
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void TickRecovery_GuardBreakExpiresOnRecoveryClock()
        {
            CombatDefenseModel model = CreateModel(out CombatDefenseData data);
            try
            {
                model.BeginGuardBreak();

                model.TickRecovery(1.5f);

                Assert.That(model.IsGuardBroken, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void TickRecovery_ZeroDeltaDoesNotAdvancePoiseOrGuardTimers()
        {
            CombatDefenseModel model = CreateModel(out CombatDefenseData data);
            try
            {
                model.ApplyPoiseDamage(40f);
                model.BeginGuardBreak();

                model.TickRecovery(0f);

                Assert.That(model.CurrentPoise, Is.EqualTo(60f));
                Assert.That(model.PoiseRecoveryDelayRemaining, Is.EqualTo(1f));
                Assert.That(model.GuardBreakRemaining, Is.EqualTo(1.5f));
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        [Test]
        public void Timer_UsesSuppliedClock()
        {
            float currentTime = 4f;
            ITimer timer = TimerFactory.ConstructTimer(2f, () => currentTime);

            timer.Start();
            currentTime = 5.5f;

            Assert.That(timer.IsComplete, Is.False);
            Assert.That(timer.TimeLeft, Is.EqualTo(0.5f));

            currentTime = 6f;

            Assert.That(timer.IsComplete, Is.True);
        }

        private static CombatDefenseModel CreateModel(out CombatDefenseData data)
        {
            data = ScriptableObject.CreateInstance<CombatDefenseData>();
            return new CombatDefenseModel(data);
        }
    }
}
