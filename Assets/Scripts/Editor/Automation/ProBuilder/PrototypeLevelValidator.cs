#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.ProBuilder;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>Checks a generated scene against its spec. Reads only; it never bakes or saves.</summary>
    public sealed class PrototypeLevelValidator
    {
        private const float TOLERANCE = 0.001f;
        private const float OPENING_INSET = 0.05f;
        private const int OPENING_PROBES = 5;

        private readonly PrototypeSpecValidator _specValidator = new();
        private readonly PrototypeContentHasher _hasher = new();

        public PrototypeValidationResult Validate(PrototypeLevelSpec spec, string scenePath)
        {
            _specValidator.Validate(spec);
            if (!PrototypeLevelScene.Exists(scenePath, spec.SpecId))
            {
                throw new PrototypeLevelException(PrototypeLevelException.TARGET_OUT_OF_SCOPE,
                    $"'{scenePath}' has not been built");
            }

            using PrototypeLevelScene level = PrototypeLevelScene.Open(scenePath);
            Dictionary<string, PrototypeElementRecord> records =
                level.Ownership.Records.ToDictionary(record => record.ElementId);
            Dictionary<PrototypeElementSpec, Transform> built = spec.Elements
                .Where(element => records.ContainsKey(element.ElementId))
                .Select(element => (element, instance: level.Find(records[element.ElementId].GlobalId)))
                .Where(pair => pair.instance != null)
                .ToDictionary(pair => pair.element, pair => pair.instance.transform);
            Physics.SyncTransforms();

            var result = new PrototypeValidationResult { SpecId = spec.SpecId, ScenePath = scenePath };
            result.Checks.Add(new PrototypeValidationCheck
            {
                Name = "scene-saved",
                Failures = level.Scene.isDirty ? new List<string> { scenePath } : new List<string>()
            });
            result.Checks.Add(new PrototypeValidationCheck
            {
                Name = "elements-match-spec",
                Failures = spec.Elements
                    .Where(element => !built.ContainsKey(element)
                        || records[element.ElementId].SpecHash != spec.ComputeHash(element))
                    .Select(element => element.ElementId)
                    .Concat(records.Keys.Except(spec.Elements.Select(element => element.ElementId)))
                    .ToList()
            });
            result.Checks.Add(Check("no-manual-edits", built, (element, instance) =>
                _hasher.Compute(instance.gameObject) == records[element.ElementId].ContentHash));
            result.Checks.Add(Check("transform", built, HasSpecTransform));
            result.Checks.Add(Check("bounds", built, HasSpecBounds));
            result.Checks.Add(Check("editable-mesh", built, (element, instance) => GetParts(instance).All(IsEditable)));
            result.Checks.Add(Check("collider", built, (element, instance) => GetParts(instance).All(HasMeshCollider)));
            result.Checks.Add(Check("material", built, (element, instance) => GetParts(instance).All(part =>
                part.GetComponent<MeshRenderer>().sharedMaterial == spec.LoadMaterial(element))));
            result.Checks.Add(Check("no-foreign-scripts", built, (element, instance) =>
                instance.GetComponentsInChildren<MonoBehaviour>(true).All(script => script is ProBuilderMesh)));
            result.Checks.Add(Check("doorway-open", built, (element, instance) =>
                element.Kind != PrototypeElementKind.Doorway || IsOpen(element, instance, level)));
            return result;
        }

        private static PrototypeValidationCheck Check(
            string name,
            Dictionary<PrototypeElementSpec, Transform> built,
            Func<PrototypeElementSpec, Transform, bool> passes)
        {
            return new PrototypeValidationCheck
            {
                Name = name,
                Failures = built.Where(pair => !passes(pair.Key, pair.Value))
                    .Select(pair => pair.Key.ElementId)
                    .ToList()
            };
        }

        private static ProBuilderMesh[] GetParts(Transform instance)
        {
            return instance.GetComponentsInChildren<ProBuilderMesh>(true);
        }

        private static bool HasSpecTransform(PrototypeElementSpec element, Transform instance)
        {
            return Vector3.Distance(instance.position, element.Position) < TOLERANCE
                && Quaternion.Angle(instance.rotation, Quaternion.Euler(0f, element.YawDegrees, 0f)) < 0.1f
                && Vector3.Distance(instance.lossyScale, Vector3.one) < TOLERANCE;
        }

        private static bool HasSpecBounds(PrototypeElementSpec element, Transform instance)
        {
            ProBuilderMesh[] parts = GetParts(instance);
            if (!element.HasGeometry)
            {
                return parts.Length == 0;
            }

            if (parts.Length == 0)
            {
                return false;
            }

            // Parts are never rotated inside their element, so an offset is enough.
            var bounds = new Bounds(parts[0].transform.localPosition, Vector3.zero);
            foreach (ProBuilderMesh part in parts)
            {
                Bounds partBounds = part.GetComponent<MeshFilter>().sharedMesh.bounds;
                partBounds.center += part.transform.localPosition;
                bounds.Encapsulate(partBounds);
            }

            var expectedCentre = new Vector3(0f, element.Dimensions.y / 2f, 0f);
            return Vector3.Distance(bounds.center, expectedCentre) < TOLERANCE
                && Vector3.Distance(bounds.size, element.Dimensions) < TOLERANCE;
        }

        private static bool IsEditable(ProBuilderMesh part)
        {
            Mesh mesh = part.GetComponent<MeshFilter>().sharedMesh;
            return part.faceCount > 0 && mesh != null && mesh.vertexCount > 0;
        }

        private static bool HasMeshCollider(ProBuilderMesh part)
        {
            return part.TryGetComponent(out MeshCollider collider)
                && collider.enabled
                && !collider.isTrigger
                && !collider.convex
                && collider.sharedMesh == part.GetComponent<MeshFilter>().sharedMesh;
        }

        // Rays against this scene's own colliders, so other loaded scenes cannot affect the answer.
        private static bool IsOpen(PrototypeElementSpec element, Transform doorway, PrototypeLevelScene level)
        {
            Collider[] colliders = level.Scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Collider>())
                .ToArray();
            float halfWidth = element.OpeningWidth / 2f - OPENING_INSET;
            float distance = element.Dimensions.z + 2f * OPENING_INSET;
            for (int column = 0; column < OPENING_PROBES; column++)
            {
                for (int row = 0; row < OPENING_PROBES; row++)
                {
                    float x = Mathf.Lerp(-halfWidth, halfWidth, column / (OPENING_PROBES - 1f));
                    float y = Mathf.Lerp(OPENING_INSET, element.OpeningHeight - OPENING_INSET, row / (OPENING_PROBES - 1f));
                    var start = new Vector3(x, y, -distance / 2f);
                    var ray = new Ray(doorway.TransformPoint(start), doorway.forward);
                    if (colliders.Any(collider => collider.Raycast(ray, out _, distance)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
#endif
