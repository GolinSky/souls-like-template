namespace SoulsLike.Core
{
    /// <summary>
    /// The one time source for gameplay timers, in seconds. It starts at zero with the application, never goes back,
    /// and stops only while a scene loads. It is never saved, so its values mean nothing in another session.
    /// </summary>
    public interface IGameplayClock
    {
        float Now { get; }
    }
}
