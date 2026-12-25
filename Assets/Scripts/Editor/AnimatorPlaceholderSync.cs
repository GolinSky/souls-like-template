using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SoulsLike.EditorTools
{
    /// <summary>
    /// Keeps the character base controller placeholder-only: every motion slot gets its own empty
    /// placeholder clip stored inside the base, and every override controller over the base keeps
    /// playing what the slot played before. Run it after adding states or blend-tree children.
    /// </summary>
    public static class AnimatorPlaceholderSync
    {
        private const string BASE_CONTROLLER_PATH = "Assets/Art/Animation/CharacterBaseAnimator.controller";
        private const string NUMBER_FORMAT = "0.##";

        [MenuItem("Tools/SoulsLike/Animation/Sync Base Animator Placeholders")]
        private static void SyncCharacterBase()
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(BASE_CONTROLLER_PATH);
            Debug.Log($"[AnimatorPlaceholderSync] {Sync(controller)}");
        }

        /// <summary>
        /// Replaces every real clip and every placeholder shared by several slots with a new unique
        /// placeholder, fills the matching entry in each override controller, deletes placeholders
        /// that no slot uses anymore, and names the new placeholders after their slots.
        /// </summary>
        public static string Sync(AnimatorController controller)
        {
            string controllerPath = AssetDatabase.GetAssetPath(controller);
            AnimatorOverrideController[] overrides = FindOverrides(controller);
            AnimatorControllerLayer[] layers = controller.layers;
            List<Slot> slots = CollectSlots(layers);

            var claimedPlaceholders = new HashSet<AnimationClip>();
            var pendingOverrides = overrides.ToDictionary(
                overrideController => overrideController,
                _ => new List<KeyValuePair<AnimationClip, AnimationClip>>());
            var finalClips = new List<AnimationClip>();
            int realClipsReplaced = 0;
            int sharedPlaceholdersSplit = 0;

            var createdSlots = new HashSet<int>();
            for (int slotIndex = 0; slotIndex < slots.Count; slotIndex++)
            {
                Slot slot = slots[slotIndex];
                bool isPlaceholder = AssetDatabase.GetAssetPath(slot.Clip) == controllerPath;
                if (isPlaceholder && claimedPlaceholders.Add(slot.Clip))
                {
                    finalClips.Add(slot.Clip);
                    continue;
                }

                var placeholder = new AnimationClip();
                AssetDatabase.AddObjectToAsset(placeholder, controller);
                foreach (AnimatorOverrideController overrideController in overrides)
                {
                    // The indexer returns the override, or the original clip when the entry is empty.
                    AnimationClip current = overrideController[slot.Clip];
                    AnimationClip target = AssetDatabase.GetAssetPath(current) == controllerPath ? null : current;
                    pendingOverrides[overrideController].Add(
                        new KeyValuePair<AnimationClip, AnimationClip>(placeholder, target));
                }

                slot.Assign(placeholder);
                finalClips.Add(placeholder);
                createdSlots.Add(slotIndex);
                if (isPlaceholder)
                {
                    sharedPlaceholdersSplit++;
                }
                else
                {
                    realClipsReplaced++;
                }
            }

            controller.layers = layers;
            EditorUtility.SetDirty(controller);

            int orphansRemoved = 0;
            foreach (AnimationClip orphan in LoadPlaceholders(controllerPath).Where(clip => !finalClips.Contains(clip)))
            {
                AssetDatabase.RemoveObjectFromAsset(orphan);
                Object.DestroyImmediate(orphan, true);
                orphansRemoved++;
            }

            NameCreatedPlaceholders(slots, finalClips, createdSlots);

            AssetDatabase.SaveAssets();
            foreach (AnimatorOverrideController overrideController in overrides)
            {
                overrideController.ApplyOverrides(pendingOverrides[overrideController]);
                EditorUtility.SetDirty(overrideController);
            }

            AssetDatabase.SaveAssets();
            string[] changedPaths = overrides.Select(AssetDatabase.GetAssetPath).Prepend(controllerPath).ToArray();
            AssetDatabase.ForceReserializeAssets(changedPaths);
            AssetDatabase.SaveAssets();

            return $"{controller.name}: {realClipsReplaced} real clip(s) replaced, {sharedPlaceholdersSplit} shared " +
                $"placeholder(s) split, {orphansRemoved} unused placeholder(s) removed, " +
                $"{overrides.Length} override(s) updated.";
        }

        /// <summary>
        /// Names only placeholders created in this run, after their state: the layer is added when the state
        /// name exists in several layers, and the blend-tree position for blend-tree children. Existing
        /// placeholders keep their names, so names given by hand survive every sync.
        /// </summary>
        private static void NameCreatedPlaceholders(
            List<Slot> slots,
            List<AnimationClip> finalClips,
            HashSet<int> createdSlots)
        {
            var layersByState = slots
                .GroupBy(slot => slot.StateName)
                .ToDictionary(group => group.Key, group => group.Select(slot => slot.LayerTag).Distinct().Count());
            var usedNames = new HashSet<string>(
                Enumerable.Range(0, slots.Count).Where(i => !createdSlots.Contains(i)).Select(i => finalClips[i].name));

            foreach (int i in createdSlots.OrderBy(index => index))
            {
                Slot slot = slots[i];
                string prefix = layersByState[slot.StateName] > 1 ? slot.LayerTag + " " : string.Empty;
                finalClips[i].name = ReserveName(prefix + slot.StateName + slot.Position, usedNames);
            }
        }

        private static AnimatorOverrideController[] FindOverrides(AnimatorController controller)
        {
            return AssetDatabase.FindAssets("t:AnimatorOverrideController")
                .Select(guid => AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(overrideController => overrideController.runtimeAnimatorController == controller)
                .ToArray();
        }

        private static AnimationClip[] LoadPlaceholders(string controllerPath)
        {
            return AssetDatabase.LoadAllAssetsAtPath(controllerPath).OfType<AnimationClip>().ToArray();
        }

        private static string ReserveName(string slotName, HashSet<string> usedNames)
        {
            string name = slotName;
            for (int suffix = 2; !usedNames.Add(name); suffix++)
            {
                name = $"{slotName}_{suffix}";
            }

            return name;
        }

        private static List<Slot> CollectSlots(AnimatorControllerLayer[] layers)
        {
            var slots = new List<Slot>();
            foreach (AnimatorControllerLayer layer in layers)
            {
                string layerTag = ToLayerTag(layer.name);
                if (layer.syncedLayerIndex >= 0)
                {
                    AnimatorStateMachine source = layers[layer.syncedLayerIndex].stateMachine;
                    VisitStates(source, state => CollectMotion(
                        layer.GetOverrideMotion(state), layerTag, state.name, string.Empty,
                        motion => layer.SetOverrideMotion(state, motion), slots));
                }
                else
                {
                    VisitStates(layer.stateMachine, state => CollectMotion(
                        state.motion, layerTag, state.name, string.Empty, motion => state.motion = motion, slots));
                }
            }

            return slots;
        }

        private static string ToLayerTag(string layerName)
        {
            string tag = layerName.Replace(" ", string.Empty);
            foreach (string suffix in new[] { "Layer", "Actions" })
            {
                if (tag.Length > suffix.Length && tag.EndsWith(suffix, StringComparison.Ordinal))
                {
                    return tag.Substring(0, tag.Length - suffix.Length);
                }
            }

            return tag;
        }

        private static void VisitStates(AnimatorStateMachine stateMachine, Action<AnimatorState> visit)
        {
            foreach (ChildAnimatorState child in stateMachine.states)
            {
                visit(child.state);
            }

            foreach (ChildAnimatorStateMachine child in stateMachine.stateMachines)
            {
                VisitStates(child.stateMachine, visit);
            }
        }

        private static void CollectMotion(
            Motion motion,
            string layerTag,
            string stateName,
            string position,
            Action<Motion> assign,
            List<Slot> slots)
        {
            if (motion is AnimationClip clip)
            {
                slots.Add(new Slot(layerTag, stateName, position, clip, placeholder => assign(placeholder)));
                return;
            }

            if (motion is not BlendTree tree)
            {
                return;
            }

            ChildMotion[] children = tree.children;
            for (int i = 0; i < children.Length; i++)
            {
                int childIndex = i;
                string childPosition = $"{position} [{DescribePosition(tree, children[i])}]";
                CollectMotion(children[i].motion, layerTag, stateName, childPosition, childMotion =>
                {
                    ChildMotion[] current = tree.children;
                    current[childIndex].motion = childMotion;
                    tree.children = current;
                    EditorUtility.SetDirty(tree);
                }, slots);
            }
        }

        private static string DescribePosition(BlendTree tree, ChildMotion child)
        {
            return tree.blendType switch
            {
                BlendTreeType.Simple1D => $"{tree.blendParameter} {Format(child.threshold)}",
                BlendTreeType.Direct => child.directBlendParameter,
                _ => $"X {Format(child.position.x)}, Y {Format(child.position.y)}",
            };
        }

        private static string Format(float value)
        {
            return value.ToString(NUMBER_FORMAT, CultureInfo.InvariantCulture);
        }

        private readonly struct Slot
        {
            public Slot(string layerTag, string stateName, string position, AnimationClip clip, Action<AnimationClip> assign)
            {
                LayerTag = layerTag;
                StateName = stateName;
                Position = position;
                Clip = clip;
                Assign = assign;
            }

            public string LayerTag { get; }
            public string StateName { get; }
            public string Position { get; }
            public AnimationClip Clip { get; }
            public Action<AnimationClip> Assign { get; }
        }
    }
}
