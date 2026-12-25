using NUnit.Framework;
using SoulsLike.Core;
using SoulsLike.Gameplay.Characters;

namespace SoulsLike.Editor.Tests.Characters
{
    public sealed class PlayerInputGateTests
    {
        [TestCase(GameState.Idle, false, false, PlayerInputMode.Full)]
        [TestCase(GameState.Idle, true, false, PlayerInputMode.None)]
        [TestCase(GameState.Idle, true, true, PlayerInputMode.Full)]
        [TestCase(GameState.Paused, false, false, PlayerInputMode.MovementOnly)]
        [TestCase(GameState.Paused, true, false, PlayerInputMode.None)]
        [TestCase(GameState.Paused, false, true, PlayerInputMode.None)]
        [TestCase(GameState.Paused, true, true, PlayerInputMode.None)]
        [TestCase(GameState.Initialized, false, false, PlayerInputMode.None)]
        [TestCase(GameState.Blocked, false, false, PlayerInputMode.None)]
        [TestCase(GameState.OnGraceSit, false, false, PlayerInputMode.None)]
        [TestCase(GameState.Ended, false, false, PlayerInputMode.None)]
        public void Decide_LivingActor(
            GameState gameState, bool isInputBlocked, bool isInLadderOperation, PlayerInputMode expected)
        {
            Assert.That(
                PlayerInputGate.Decide(gameState, true, isInputBlocked, isInLadderOperation),
                Is.EqualTo(expected));
        }

        [TestCase(GameState.Idle, false)]
        [TestCase(GameState.Idle, true)]
        [TestCase(GameState.Paused, false)]
        public void Decide_DeadActor_GetsNoInput(GameState gameState, bool isInLadderOperation)
        {
            Assert.That(
                PlayerInputGate.Decide(gameState, false, false, isInLadderOperation),
                Is.EqualTo(PlayerInputMode.None));
        }
    }
}
