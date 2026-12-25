namespace SoulsLike.Flow
{
    public interface IGameStateObserver
    {
        void OnGameStateChanged(GameState newState);
    }
}
