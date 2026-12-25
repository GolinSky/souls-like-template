#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.ProBuilder;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>Reports the generated elements of an owned scene without changing it.</summary>
    public sealed class PrototypeLevelInspector
    {
        private readonly PrototypeContentHasher _hasher = new();

        /// <param name="scenePath">The owned scene.</param>
        /// <param name="elementId">One element, or empty for all of them.</param>
        public List<PrototypeElementReport> Inspect(string scenePath, string elementId)
        {
            using PrototypeLevelScene level = PrototypeLevelScene.Open(scenePath);
            List<PrototypeElementReport> reports = level.Ownership.Records
                .Where(record => string.IsNullOrEmpty(elementId) || record.ElementId == elementId)
                .Select(record => Report(record, level.Find(record.GlobalId)))
                .ToList();
            if (reports.Count == 0)
            {
                throw new PrototypeLevelException(PrototypeLevelException.ELEMENT_NOT_FOUND,
                    $"'{scenePath}' owns no element '{elementId}'");
            }

            return reports;
        }

        private PrototypeElementReport Report(PrototypeElementRecord record, GameObject element)
        {
            var report = new PrototypeElementReport { ElementId = record.ElementId, GlobalId = record.GlobalId };
            if (element == null)
            {
                report.ManuallyEdited = true;
                return report;
            }

            report.Found = true;
            report.TopologyRevision = _hasher.Compute(element);
            report.ManuallyEdited = report.TopologyRevision != record.ContentHash;
            report.Position = ToArray(element.transform.position);

            ProBuilderMesh[] parts = element.GetComponentsInChildren<ProBuilderMesh>();
            report.Parts.AddRange(parts.Select(Report));
            if (parts.Length > 0)
            {
                Bounds bounds = parts[0].GetComponent<MeshRenderer>().bounds;
                foreach (ProBuilderMesh part in parts)
                {
                    bounds.Encapsulate(part.GetComponent<MeshRenderer>().bounds);
                }

                report.BoundsMin = ToArray(bounds.min);
                report.BoundsMax = ToArray(bounds.max);
            }

            return report;
        }

        private static PrototypePartReport Report(ProBuilderMesh part)
        {
            var report = new PrototypePartReport
            {
                Name = part.name,
                VertexCount = part.vertexCount,
                FaceCount = part.faceCount
            };
            report.Materials.AddRange(
                part.GetComponent<MeshRenderer>().sharedMaterials.Select(AssetDatabase.GetAssetPath));
            if (part.TryGetComponent(out Collider collider))
            {
                report.Collider = collider.GetType().Name;
                report.ColliderEnabled = collider.enabled;
            }

            return report;
        }

        private static float[] ToArray(Vector3 value)
        {
            return new[] { value.x, value.y, value.z };
        }
    }
}
#endif
