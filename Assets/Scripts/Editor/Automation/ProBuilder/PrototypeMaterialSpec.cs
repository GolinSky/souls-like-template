#if UNITY_EDITOR
using System;
using Newtonsoft.Json;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    [Serializable]
    public sealed class PrototypeMaterialSpec
    {
        [JsonProperty(Required = Required.Always)] public string Role;
        [JsonProperty(Required = Required.Always)] public string Path;
    }
}
#endif
