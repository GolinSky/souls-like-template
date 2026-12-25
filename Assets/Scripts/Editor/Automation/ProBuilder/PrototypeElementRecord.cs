#if UNITY_EDITOR
using System;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>What the builder last generated for one element.</summary>
    [Serializable]
    public sealed class PrototypeElementRecord
    {
        public string ElementId;
        public string GlobalId;
        public string SpecHash;
        public string ContentHash;
    }
}
#endif
