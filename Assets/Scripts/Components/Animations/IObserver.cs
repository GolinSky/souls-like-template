using SoulsLike.Gameplay.Characters;

namespace SoulsLike.Gameplay.Animation
{
    public interface IObserver<in T>
    {
        void UpdateState(T arg);
    }
}
