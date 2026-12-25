using SoulsLike.Core;

namespace SoulsLike.Gameplay.Characters
{
    /// <summary>The one rule that decides which local input reaches the actor.</summary>
    public static class PlayerInputGate
    {
        public static PlayerInputMode Decide(
            GameState gameState,
            bool isAlive,
            bool isInputBlocked,
            bool isInLadderOperation)
        {
            if (!isAlive || (isInputBlocked && !isInLadderOperation))
            {
                return PlayerInputMode.None;
            }

            return gameState switch
            {
                GameState.Idle => PlayerInputMode.Full,
                GameState.Paused when !isInLadderOperation => PlayerInputMode.MovementOnly,
                _ => PlayerInputMode.None
            };
        }
    }
}
