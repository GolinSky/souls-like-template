using System;
using SoulsLike.Platform.Audio;

namespace SoulsLike.Platform.Settings
{
    [Serializable]
    public sealed class GameSettingsData
    {
        public int SchemaVersion = SettingsSchema.CURRENT_VERSION;
        public AudioSettingsData Audio = new();
        public CameraSettingsData Camera = new();
        public GraphicsSettingsData Graphics = new();
        public ControlsSettingsData Controls = new();
    }
}
