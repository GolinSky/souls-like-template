namespace SoulsLike.Gameplay.Entities
{
    public interface IVisibilityObserver
    {
        void OnVisibilityChanged(bool isVisible);
    }
}
