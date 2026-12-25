using System.Linq;
using NUnit.Framework;
using SoulsLike.EditorTools;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SoulsLike.Editor.Tests.Animation
{
    public sealed class AnimatorPlaceholderSyncTests
    {
        private const string FOLDER = "Assets/__AnimatorPlaceholderSyncTests";
        private const string CONTROLLER_PATH = FOLDER + "/Base.controller";
        private const string OVERRIDE_PATH = FOLDER + "/Moveset.overrideController";

        private AnimatorController _controller;
        private AnimatorOverrideController _override;
        private AnimationClip _idleClip;
        private AnimationClip _walkClip;
        private AnimationClip _idleOverrideClip;

        [SetUp]
        public void SetUp()
        {
            AssetDatabase.CreateFolder("Assets", "__AnimatorPlaceholderSyncTests");
            _idleClip = CreateClip("Idle");
            _walkClip = CreateClip("Walk");
            _idleOverrideClip = CreateClip("IdleOverride");

            _controller = AnimatorController.CreateAnimatorControllerAtPath(CONTROLLER_PATH);
            AnimatorStateMachine root = _controller.layers[0].stateMachine;
            root.AddState("Idle").motion = _idleClip;
            AnimatorState locomotion = _controller.CreateBlendTreeInController("Locomotion", out BlendTree tree);
            tree.useAutomaticThresholds = false;
            tree.AddChild(_idleClip, 0f);
            tree.AddChild(_walkClip, 2.5f);
            Assert.That(locomotion, Is.Not.Null);

            _override = new AnimatorOverrideController(_controller);
            AssetDatabase.CreateAsset(_override, OVERRIDE_PATH);
            _override[_idleClip] = _idleOverrideClip;
            AssetDatabase.SaveAssets();
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(FOLDER);
        }

        [Test]
        public void Sync_ReplacesRealClipsWithUniquePlaceholders_AndOverridesKeepPlaying()
        {
            AnimatorPlaceholderSync.Sync(_controller);

            AnimationClip[] placeholders = SubAssetClips();
            Assert.That(placeholders.Length, Is.EqualTo(3), "Idle state and both blend-tree children need their own slot.");
            Assert.That(_controller.animationClips.All(clip => placeholders.Contains(clip)), Is.True,
                "The base must reference only its own placeholder clips.");

            Assert.That(_override[Placeholder("Idle")], Is.EqualTo(_idleOverrideClip));
            Assert.That(_override[Placeholder("Locomotion [Blend 0]")], Is.EqualTo(_idleOverrideClip));
            Assert.That(_override[Placeholder("Locomotion [Blend 2.5]")], Is.EqualTo(_walkClip));
        }

        [Test]
        public void Sync_SplitsSharedPlaceholder_AndRemovesUnusedPlaceholders()
        {
            AnimatorPlaceholderSync.Sync(_controller);
            AnimatorStateMachine root = _controller.layers[0].stateMachine;
            AnimationClip idlePlaceholder = Placeholder("Idle");
            idlePlaceholder.name = "Custom Idle";
            root.AddState("Copy").motion = idlePlaceholder;
            root.RemoveState(root.states.Single(child => child.state.name == "Locomotion").state);

            AnimatorPlaceholderSync.Sync(_controller);

            AnimationClip copyPlaceholder = Placeholder("Copy");
            Assert.That(copyPlaceholder, Is.Not.EqualTo(idlePlaceholder));
            Assert.That(_override[copyPlaceholder], Is.EqualTo(_idleOverrideClip),
                "A split slot must keep the override of the placeholder it was copied from.");
            Assert.That(SubAssetClips().Select(clip => clip.name),
                Is.EquivalentTo(new[] { "Custom Idle", "Copy" }), "Sync must keep names given by hand.");
        }

        [Test]
        public void Sync_PrefixesLayerOnlyForStatesSharedAcrossLayers()
        {
            _controller.AddLayer("UpperBodyActions");
            _controller.layers[1].stateMachine.AddState("Idle").motion = _walkClip;

            AnimatorPlaceholderSync.Sync(_controller);

            Assert.That(SubAssetClips().Select(clip => clip.name), Is.EquivalentTo(new[]
            {
                "Base Idle", "UpperBody Idle", "Locomotion [Blend 0]", "Locomotion [Blend 2.5]",
            }));
            Assert.That(_override[Placeholder("UpperBody Idle")], Is.EqualTo(_walkClip));
        }

        private static AnimationClip CreateClip(string name)
        {
            var clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, $"{FOLDER}/{name}.anim");
            return clip;
        }

        private static AnimationClip[] SubAssetClips()
        {
            return AssetDatabase.LoadAllAssetsAtPath(CONTROLLER_PATH).OfType<AnimationClip>().ToArray();
        }

        private static AnimationClip Placeholder(string name)
        {
            return SubAssetClips().Single(clip => clip.name == name);
        }
    }
}
