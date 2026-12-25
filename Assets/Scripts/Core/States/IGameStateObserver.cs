namespace SoulsLike.Core
{
    public interface IGameStateObserver
    {
        void OnGameStateChanged(GameState newState);
    }
}
