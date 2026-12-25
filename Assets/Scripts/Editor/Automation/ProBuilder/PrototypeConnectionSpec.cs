#if UNITY_EDITOR
using System;
using Newtonsoft.Json;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    [Serializable]
    public sealed class PrototypeConnectionSpec
    {
        [JsonProperty(Required = Required.Always)] public string From;
        [JsonProperty(Required = Required.Always)] public string To;
    }
}
#endif
