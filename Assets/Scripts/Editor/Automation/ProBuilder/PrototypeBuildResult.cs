#if UNITY_EDITOR
using System.Collections.Generic;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    public sealed class PrototypeBuildResult
    {
        public string SpecId;
        public string ScenePath;
        public bool Preview;
        public List<string> Created = new();
        public List<string> Updated = new();
        public List<string> Removed = new();
        public List<string> Unchanged = new();
        public List<string> ChangedAssets = new();

        public bool HasChanges => Created.Count + Updated.Count + Removed.Count > 0;
    }
}
#endif
