namespace SoulsLike.Core
{
    public interface IObserver<in T>
    {
        void UpdateState(T arg);
    }
}
