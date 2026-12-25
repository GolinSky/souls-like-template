using NUnit.Framework;
using SoulsLike.Gameplay.Combat;

namespace SoulsLike.Editor.Tests.Combat
{
    /// <summary>Verifies that the health model limits authored values to usable ranges.</summary>
    public sealed class HealthModelTests
    {
        [Test]
        public void Constructor_ValuesAboveTheirRange_AreLimited()
        {
            HealthModel model = new HealthModel(new TestHealthData(500f, 2f));

            Assert.That(model.MaxHealth, Is.EqualTo(500f));
            Assert.That(model.GuardStaminaRecoveryMultiplier, Is.EqualTo(1f));
            Assert.That(new HealthModel(new TestHealthData(100f, 0.5f, 500f)).StartingHealth, Is.EqualTo(100f));
        }

        [Test]
        public void Constructor_NegativeValues_AreRaisedToTheMinimum()
        {
            HealthModel model = new HealthModel(new TestHealthData(-5f, -5f));

            Assert.That(model.MaxHealth, Is.EqualTo(1f));
            Assert.That(model.MaxFocus, Is.EqualTo(1f));
            Assert.That(model.MaxStamina, Is.EqualTo(1f));
            Assert.That(model.StartingHealth, Is.Zero);
            Assert.That(model.StartingFocus, Is.Zero);
            Assert.That(model.StartingStamina, Is.Zero);
            Assert.That(model.StaminaRecoveryPerSecond, Is.Zero);
            Assert.That(model.StaminaRecoveryDelaySeconds, Is.Zero);
            Assert.That(model.GuardStaminaRecoveryMultiplier, Is.Zero);
            Assert.That(model.InvulnerableOnSpawnSeconds, Is.Zero);
            Assert.That(model.Stats.IsAlive, Is.False);
        }

        private sealed class TestHealthData : IHealthData
        {
            private readonly float _value;
            private readonly float _startingValue;

            public TestHealthData(float value, float guardMultiplier) : this(value, guardMultiplier, value)
            {
            }

            public TestHealthData(float value, float guardMultiplier, float startingValue)
            {
                _value = value;
                _startingValue = startingValue;
                GuardStaminaRecoveryMultiplier = guardMultiplier;
            }

            public float MaxHealth => _value;
            public float StartingHealth => _startingValue;
            public float MaxFocus => _value;
            public float StartingFocus => _startingValue;
            public float MaxStamina => _value;
            public float StartingStamina => _startingValue;
            public float StaminaRecoveryPerSecond => _value;
            public float StaminaRecoveryDelaySeconds => _value;
            public float GuardStaminaRecoveryMultiplier { get; }
            public bool CanDie => true;
            public float InvulnerableOnSpawnSeconds => _value;
        }
    }
}
