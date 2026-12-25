using NUnit.Framework;
using SoulsLike.Gameplay.Movement;
using UnityEditor;

namespace SoulsLike.Editor.Tests.Movement
{
    /// <summary>Verifies that the movement model passes engine-typed authored values on as plain numbers.</summary>
    public sealed class MovementModelTests
    {
        private const string MOVEMENT_DATA_PATH = "Assets/Settings/Player/MovementData.asset";

        [Test]
        public void EvaluateSpeedChangeRate_MatchesTheAuthoredCurve([Values(0f, 0.1f, 0.5f, 1f, 5f)] float time)
        {
            MovementData data = AssetDatabase.LoadAssetAtPath<MovementData>(MOVEMENT_DATA_PATH);
            MovementModel model = new MovementModel(data);

            Assert.That(model.EvaluateSpeedChangeRate(time), Is.EqualTo(data.SpeedChangeRate.Evaluate(time)));
        }

        [Test]
        public void GroundProbeMask_MatchesTheAuthoredLayers()
        {
            MovementData data = AssetDatabase.LoadAssetAtPath<MovementData>(MOVEMENT_DATA_PATH);
            MovementModel model = new MovementModel(data);

            Assert.That(model.GroundProbeMask, Is.EqualTo(data.GroundProbeMask.value));
        }
    }
}
