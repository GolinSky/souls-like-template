#if UNITY_EDITOR
using System;
using Newtonsoft.Json;
using UnityEngine;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>
    /// One level element. The origin is the bottom centre of its bounds, in metres, +Y up;
    /// stairs and ramps ascend along local +Z. Dimensions are mesh size, never transform scale.
    /// </summary>
    [Serializable]
    public sealed class PrototypeElementSpec
    {
        [JsonProperty(Required = Required.Always)] public string ElementId;
        [JsonProperty(Required = Required.Always)] public PrototypeElementKind Kind;
        [JsonProperty(Required = Required.Always)] public Vector3 Position;
        [JsonProperty(Required = Required.Always)] public float YawDegrees;
        public Vector3 Dimensions;
        public string MaterialRole;
        public float OpeningWidth;
        public float OpeningHeight;
        public int StepCount;

        public bool HasGeometry => Kind != PrototypeElementKind.Marker;
    }
}
#endif
