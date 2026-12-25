using SoulsLike.Core;

namespace SoulsLike.Editor.Tests
{
    public sealed class FakeGameplayClock : IGameplayClock
    {
        public float Now { get; set; }
    }
}
