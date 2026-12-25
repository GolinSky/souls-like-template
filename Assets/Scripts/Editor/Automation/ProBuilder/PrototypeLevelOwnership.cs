#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>
    /// Editor sidecar of one generated scene. It proves which objects the builder owns, so the scene
    /// itself carries no authoring component.
    /// </summary>
    public sealed class PrototypeLevelOwnership : ScriptableObject
    {
        [SerializeField] private string specId;
        [SerializeField] private string rootGlobalId;
        [SerializeField] private List<PrototypeElementRecord> records = new();

        public string SpecId => specId;
        public string RootGlobalId => rootGlobalId;
        public IReadOnlyList<PrototypeElementRecord> Records => records;

        public void Record(string ownerSpecId, string rootId, List<PrototypeElementRecord> elementRecords)
        {
            specId = ownerSpecId;
            rootGlobalId = rootId;
            records = elementRecords;
        }
    }
}
#endif
