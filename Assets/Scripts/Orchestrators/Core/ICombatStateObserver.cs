namespace SoulsLike.Flow
{
    public interface ICombatStateObserver
    {
        void OnCombatStateChanged(CombatState newState);
    }
}
