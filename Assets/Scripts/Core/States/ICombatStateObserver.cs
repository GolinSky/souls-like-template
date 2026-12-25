namespace SoulsLike.Core
{
    public interface ICombatStateObserver
    {
        void OnCombatStateChanged(CombatState newState);
    }
}
