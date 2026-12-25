#if UNITY_EDITOR
using System.Collections.Generic;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>Observed state of one generated element. Vectors are x, y, z in world space.</summary>
    public sealed class PrototypeElementReport
    {
        public string ElementId;
        public string GlobalId;
        public bool Found;
        public bool ManuallyEdited;
        public string TopologyRevision;
        public float[] Position;
        public float[] BoundsMin;
        public float[] BoundsMax;
        public List<PrototypePartReport> Parts = new();
    }
}
#endif
