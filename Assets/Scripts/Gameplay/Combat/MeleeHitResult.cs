
namespace SoulsLike.Gameplay.Combat
{
    public readonly struct MeleeHitResult
    {
        public MeleeHitResultType Type { get; }
        public HitDirection Direction { get; }

        public MeleeHitResult(
            MeleeHitResultType type,
            HitDirection direction)
        {
            Type = type;
            Direction = direction;
        }
    }
}
