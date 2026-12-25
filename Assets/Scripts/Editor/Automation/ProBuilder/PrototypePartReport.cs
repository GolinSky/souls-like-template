#if UNITY_EDITOR
using System.Collections.Generic;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    public sealed class PrototypePartReport
    {
        public string Name;
        public int VertexCount;
        public int FaceCount;
        public List<string> Materials = new();
        public string Collider;
        public bool ColliderEnabled;
    }
}
#endif
