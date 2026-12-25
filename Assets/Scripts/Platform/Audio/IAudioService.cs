using SoulsLike.Core;

namespace SoulsLike.Platform.Audio
{
    public interface IAudioService
    {
        float BaseVolume { get; }
        IAudioSettingsData CurrentSettings { get; }
        void AddObserver(IObserver<IAudioSettingsData> observer);
        void RemoveObserver(IObserver<IAudioSettingsData> observer);
        void UpdateSettings(IAudioSettingsData newSettings);
        void ApplySettings(AudioSettingsData settings);
    }
}
