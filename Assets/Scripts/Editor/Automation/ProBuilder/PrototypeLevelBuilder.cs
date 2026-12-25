#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>
    /// Brings an owned scene in line with a spec. Touches only elements whose spec changed, and stops
    /// before any write when a generated element was edited by hand.
    /// </summary>
    public sealed class PrototypeLevelBuilder
    {
        private readonly PrototypeSpecValidator _specValidator = new();
        private readonly PrototypeContentHasher _hasher = new();
        private readonly PrototypeGeometry _geometry = new();

        public PrototypeBuildResult Build(PrototypeLevelSpec spec, string scenePath, bool preview)
        {
            _specValidator.Validate(spec);
            bool exists = PrototypeLevelScene.Exists(scenePath, spec.SpecId);
            List<string> dirtyScenes = AgentTestSafetyCommands.FindDirtyScenes();
            if (dirtyScenes.Count > 0)
            {
                throw new PrototypeLevelException(PrototypeLevelException.BLOCKED_DIRTY_SCENE, dirtyScenes.ToArray());
            }

            var result = new PrototypeBuildResult { SpecId = spec.SpecId, ScenePath = scenePath, Preview = preview };
            if (!exists && preview)
            {
                result.Created.AddRange(spec.Elements.Select(element => element.ElementId));
                return result;
            }

            using PrototypeLevelScene level = exists
                ? PrototypeLevelScene.Open(scenePath)
                : PrototypeLevelScene.Create(scenePath);
            RequireNoManualEdits(level);
            Compare(spec, level.Ownership, result);
            if (preview || !result.HasChanges)
            {
                return result;
            }

            Apply(spec, level, result);
            result.ChangedAssets.Add(scenePath);
            result.ChangedAssets.Add(PrototypeLevelScene.GetMetadataPath(scenePath));
            return result;
        }

        private void RequireNoManualEdits(PrototypeLevelScene level)
        {
            var conflicts = new List<string>();
            foreach (PrototypeElementRecord record in level.Ownership.Records)
            {
                GameObject element = level.Find(record.GlobalId);
                if (element == null || _hasher.Compute(element) != record.ContentHash)
                {
                    conflicts.Add(record.ElementId);
                }
            }

            if (conflicts.Count > 0)
            {
                throw new PrototypeLevelException(PrototypeLevelException.MANUAL_EDIT_CONFLICT, conflicts.ToArray());
            }
        }

        private static void Compare(PrototypeLevelSpec spec, PrototypeLevelOwnership ownership, PrototypeBuildResult result)
        {
            Dictionary<string, PrototypeElementRecord> records =
                ownership.Records.ToDictionary(record => record.ElementId);
            foreach (PrototypeElementSpec element in spec.Elements)
            {
                List<string> target = !records.Remove(element.ElementId, out PrototypeElementRecord record)
                    ? result.Created
                    : record.SpecHash == spec.ComputeHash(element) ? result.Unchanged : result.Updated;
                target.Add(element.ElementId);
            }

            result.Removed.AddRange(records.Keys);
        }

        private void Apply(PrototypeLevelSpec spec, PrototypeLevelScene level, PrototypeBuildResult result)
        {
            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            try
            {
                Dictionary<string, GameObject> elements = level.Ownership.Records
                    .ToDictionary(record => record.ElementId, record => level.Find(record.GlobalId));
                GameObject root = elements.Count > 0
                    ? level.Find(level.Ownership.RootGlobalId)
                    : CreateObject(spec.SpecId);

                foreach (string elementId in result.Removed)
                {
                    Undo.DestroyObjectImmediate(elements[elementId]);
                }

                foreach (PrototypeElementSpec element in spec.Elements)
                {
                    if (result.Created.Contains(element.ElementId))
                    {
                        elements[element.ElementId] = CreateObject(element.ElementId);
                        elements[element.ElementId].transform.SetParent(root.transform, false);
                    }
                    else if (!result.Updated.Contains(element.ElementId))
                    {
                        continue;
                    }

                    BuildElement(spec, element, elements[element.ElementId].transform);
                }

                // A pending undo record would mark the scene dirty again on the next frame.
                Undo.FlushUndoRecordObjects();
                level.SaveScene();
                RecordOwnership(spec, level, root, elements);
            }
            catch
            {
                Undo.RevertAllDownToGroup(undoGroup);
                throw;
            }
        }

        // An updated element keeps its GameObject, so references to it survive.
        private void BuildElement(PrototypeLevelSpec spec, PrototypeElementSpec element, Transform transform)
        {
            while (transform.childCount > 0)
            {
                Undo.DestroyObjectImmediate(transform.GetChild(0).gameObject);
            }

            Undo.RecordObject(transform, "Build prototype element");
            transform.localPosition = element.Position;
            transform.localRotation = Quaternion.Euler(0f, element.YawDegrees, 0f);
            if (!element.HasGeometry)
            {
                return;
            }

            _geometry.Build(element, spec.LoadMaterial(element), transform);
            foreach (Transform part in transform)
            {
                Undo.RegisterCreatedObjectUndo(part.gameObject, "Build prototype element");
            }
        }

        private void RecordOwnership(
            PrototypeLevelSpec spec, PrototypeLevelScene level, GameObject root, Dictionary<string, GameObject> elements)
        {
            List<PrototypeElementRecord> records = spec.Elements
                .Select(element => new PrototypeElementRecord
                {
                    ElementId = element.ElementId,
                    GlobalId = GetGlobalId(elements[element.ElementId]),
                    SpecHash = spec.ComputeHash(element),
                    ContentHash = _hasher.Compute(elements[element.ElementId])
                })
                .ToList();
            level.Ownership.Record(spec.SpecId, GetGlobalId(root), records);
            level.SaveOwnership();
        }

        private static GameObject CreateObject(string name)
        {
            var gameObject = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(gameObject, "Build prototype element");
            return gameObject;
        }

        private static string GetGlobalId(GameObject gameObject)
        {
            return GlobalObjectId.GetGlobalObjectIdSlow(gameObject).ToString();
        }
    }
}
#endif
