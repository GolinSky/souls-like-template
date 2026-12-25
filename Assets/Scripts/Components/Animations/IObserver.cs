using SoulsLike.Entities.Character;

namespace SoulsLike.Gameplay.Animation
{
    public interface IObserver<in T>
    {
        void UpdateState(T arg);
    }
}
