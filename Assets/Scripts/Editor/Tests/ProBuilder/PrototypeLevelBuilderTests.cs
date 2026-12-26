#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SoulsLike.Editor.Automation;
using SoulsLike.Editor.Automation.ProBuilder;
using Unity.Pipeline.Commands;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SoulsLike.Editor.Tests.ProBuilder
{
    public sealed class PrototypeLevelBuilderTests
    {
        private const string SPEC = @"{
            ""schemaVersion"": 1, ""specId"": ""builder-test"",
            ""materials"": [{ ""role"": ""gray"", ""path"": ""Assets/ThirdParty/Jorjouto/ACS/Sample/SampleCharacter/Materials/Mat_Gray_HDRP.mat"" }],
            ""entryId"": ""start"", ""exitId"": ""ramp"",
            ""connections"": [{ ""from"": ""start"", ""to"": ""floor"" }, { ""from"": ""floor"", ""to"": ""ramp"" }],
            ""elements"": [
                { ""elementId"": ""floor"", ""kind"": ""floor"", ""position"": { ""x"": 0, ""y"": -0.5, ""z"": 0 }, ""yawDegrees"": 0, ""dimensions"": { ""x"": 10, ""y"": 0.5, ""z"": 8 }, ""materialRole"": ""gray"" },
                { ""elementId"": ""door"", ""kind"": ""doorway"", ""position"": { ""x"": 0, ""y"": 0, ""z"": 4 }, ""yawDegrees"": 30, ""dimensions"": { ""x"": 6, ""y"": 3, ""z"": 0.4 }, ""materialRole"": ""gray"", ""openingWidth"": 2, ""openingHeight"": 2.2 },
                { ""elementId"": ""stairs"", ""kind"": ""stairs"", ""position"": { ""x"": 20, ""y"": 0, ""z"": 0 }, ""yawDegrees"": 0, ""dimensions"": { ""x"": 2, ""y"": 1, ""z"": 4 }, ""materialRole"": ""gray"", ""stepCount"": 4 },
                { ""elementId"": ""ramp"", ""kind"": ""ramp"", ""position"": { ""x"": 30, ""y"": 0, ""z"": 0 }, ""yawDegrees"": -90, ""dimensions"": { ""x"": 2, ""y"": 1, ""z"": 4 }, ""materialRole"": ""gray"" },
                { ""elementId"": ""start"", ""kind"": ""marker"", ""position"": { ""x"": 0, ""y"": 0, ""z"": -2 }, ""yawDegrees"": 0 }
            ] }";

        private readonly PrototypeLevelBuilder _builder = new();
        private string _scenePath;
        private PrototypeLevelSpec _spec;

        [SetUp]
        public void SetUp()
        {
            _scenePath = $"{PrototypeLevelScene.SCENE_FOLDER}/Builder Test {Guid.NewGuid():N}.unity";
            _spec = PrototypeLevelSpec.Parse(SPEC);
        }

        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AssetDatabase.DeleteAsset(_scenePath);
            AssetDatabase.DeleteAsset(PrototypeLevelScene.GetMetadataPath(_scenePath));
        }

        [Test]
        public void Build_InvalidSpec_ReportsEveryErrorAndWritesNothing()
        {
            Element("floor").Dimensions.y = 0f;
            Element("door").OpeningWidth = Element("door").Dimensions.x;
            Element("stairs").StepCount = 0;
            Element("ramp").MaterialRole = "unknown";
            _spec.ExitId = "missing";

            PrototypeLevelException exception = BuildFails();

            Assert.That(exception.Code, Is.EqualTo(PrototypeLevelException.SPEC_INVALID));
            Assert.That(exception.Details.Count, Is.EqualTo(5), exception.Message);
            AssertNothingWritten();
        }

        [TestCase(@"{ ""schemaVersion"": 1 }")]
        [TestCase(@"{ not json")]
        public void Parse_MalformedSpec_IsInvalid(string json)
        {
            var exception = Assert.Throws<PrototypeLevelException>(() => PrototypeLevelSpec.Parse(json));

            Assert.That(exception.Code, Is.EqualTo(PrototypeLevelException.SPEC_INVALID));
        }

        [Test]
        public void Parse_UnknownField_IsInvalid()
        {
            var exception = Assert.Throws<PrototypeLevelException>(
                () => PrototypeLevelSpec.Parse(SPEC.Replace("stepCount", "steps")));

            Assert.That(exception.Code, Is.EqualTo(PrototypeLevelException.SPEC_INVALID));
        }

        [TestCase("Assets/Scenes/Builder Test.unity")]
        [TestCase("Assets/Prototypes/ProBuilder/Scenes/../Builder Test.unity")]
        [TestCase("Assets/Prototypes/ProBuilder/Scenes/Builder Test.asset")]
        public void Build_TargetOutsideTheSceneFolder_IsRefusedWithoutWrites(string scenePath)
        {
            _scenePath = scenePath;

            Assert.That(BuildFails().Code, Is.EqualTo(PrototypeLevelException.TARGET_OUT_OF_SCOPE));
            AssertNothingWritten();
        }

        [Test]
        public void Build_SceneNotOwnedByTheSpec_IsRefused()
        {
            Build();
            _spec.SpecId = "another-level";

            Assert.That(BuildFails().Code, Is.EqualTo(PrototypeLevelException.TARGET_OUT_OF_SCOPE));
        }

        [Test]
        public void Build_WithUnsavedScene_IsBlockedAndKeepsTheScene()
        {
            var unsaved = new GameObject("Unsaved work");
            EditorSceneManager.MarkSceneDirty(unsaved.scene);

            Assert.That(BuildFails().Code, Is.EqualTo(PrototypeLevelException.BLOCKED_DIRTY_SCENE));
            Assert.That(unsaved.scene.isDirty, Is.True);
            AssertNothingWritten();
        }

        [Test]
        public void Build_Preview_ReportsElementsAndWritesNothing()
        {
            PrototypeBuildResult result = _builder.Build(_spec, _scenePath, true);

            Assert.That(result.Created, Is.EqualTo(_spec.Elements.Select(element => element.ElementId)));
            Assert.That(result.ChangedAssets, Is.Empty);
            AssertNothingWritten();
        }

        [Test]
        public void Build_SavedAndReloaded_MatchesTheSpec()
        {
            PrototypeBuildResult result = Build();
            Reload();

            PrototypeValidationResult validation = new PrototypeLevelValidator().Validate(_spec, _scenePath);
            Assert.That(validation.Checks.Where(check => !check.Passed).Select(check => check.Name), Is.Empty);
            Assert.That(result.ChangedAssets.All(AssetDatabase.AssetPathExists), Is.True);

            List<PrototypeElementReport> elements = new PrototypeLevelInspector().Inspect(_scenePath, string.Empty);
            PrototypeElementReport floor = elements.Single(element => element.ElementId == "floor");
            Assert.That(floor.BoundsMin, Is.EqualTo(new[] { -5f, -0.5f, -4f }).Within(0.001f));
            Assert.That(floor.BoundsMax, Is.EqualTo(new[] { 5f, 0f, 4f }).Within(0.001f));
            Assert.That(elements.SelectMany(element => element.Parts).All(part =>
                part.FaceCount > 0 && part.ColliderEnabled && part.Collider == nameof(MeshCollider)), Is.True);
        }

        // The ramp is 1 m high and its top edge is at x 28. The platform is 4 m wide.
        [TestCase(26f, 1f, true, TestName = "Validate_RampFlushWithThePlatform_Passes")]
        [TestCase(26f, 1.2f, true, TestName = "Validate_RampBelowThePlatformByOneStep_Passes")]
        [TestCase(27.8f, 1f, false, TestName = "Validate_RampInsideThePlatform_FailsRampStep")]
        [TestCase(26f, 1.5f, false, TestName = "Validate_RampBelowThePlatform_FailsRampStep")]
        [TestCase(26f, 0.5f, false, TestName = "Validate_RampAboveThePlatform_FailsRampStep")]
        public void Validate_RampJoiningAPlatform(float platformX, float platformHeight, bool passes)
        {
            var platform = new PrototypeElementSpec
            {
                ElementId = "platform",
                Kind = PrototypeElementKind.Platform,
                Position = new Vector3(platformX, 0f, 0f),
                Dimensions = new Vector3(4f, platformHeight, 2f),
                MaterialRole = "gray"
            };
            _spec.Elements = _spec.Elements.Append(platform).ToArray();
            Build();

            PrototypeValidationResult validation = new PrototypeLevelValidator().Validate(_spec, _scenePath);

            Assert.That(validation.Checks.Where(check => !check.Passed).Select(check => check.Name),
                Is.EqualTo(passes ? Array.Empty<string>() : new[] { "ramp-step" }));
            Assert.That(validation.Checks.SelectMany(check => check.Failures),
                Is.EqualTo(passes ? Array.Empty<string>() : new[] { "ramp" }));
        }

        [Test]
        public void Build_Unchanged_IsANoOpWithTheSameObjects()
        {
            Build();
            Reload();
            byte[] scene = File.ReadAllBytes(_scenePath);
            byte[] metadata = File.ReadAllBytes(PrototypeLevelScene.GetMetadataPath(_scenePath));

            PrototypeBuildResult result = Build();

            Assert.That(result.HasChanges, Is.False);
            Assert.That(result.Unchanged, Has.Count.EqualTo(_spec.Elements.Length));
            Assert.That(result.ChangedAssets, Is.Empty);
            Assert.That(File.ReadAllBytes(_scenePath), Is.EqualTo(scene));
            Assert.That(File.ReadAllBytes(PrototypeLevelScene.GetMetadataPath(_scenePath)), Is.EqualTo(metadata));
        }

        [UnityTest]
        public IEnumerator Build_SceneLeftOpen_StaysSavedOnLaterFrames()
        {
            Reload();
            Build();
            yield return null;
            yield return null;
            Assert.That(AgentTestSafetyCommands.FindDirtyScenes(), Is.Empty, "after creating the level");

            Element("door").Dimensions.y = 4f;
            Build();
            yield return null;
            yield return null;
            Assert.That(AgentTestSafetyCommands.FindDirtyScenes(), Is.Empty, "after updating the level");
            Assert.That(Build().HasChanges, Is.False);
        }

        [Test]
        public void Build_ChangedAndRemovedElements_LeavesTheRestAlone()
        {
            Build();
            Dictionary<string, PrototypeElementReport> before = Inspect();
            Element("floor").Dimensions.x = 12f;
            _spec.Elements = _spec.Elements.Where(element => element.ElementId != "stairs").ToArray();

            PrototypeBuildResult result = Build();
            Reload();
            Dictionary<string, PrototypeElementReport> after = Inspect();

            Assert.That(result.Updated, Is.EqualTo(new[] { "floor" }));
            Assert.That(result.Removed, Is.EqualTo(new[] { "stairs" }));
            Assert.That(after.Keys, Is.EquivalentTo(new[] { "floor", "door", "ramp", "start" }));
            Assert.That(after["floor"].GlobalId, Is.EqualTo(before["floor"].GlobalId));
            Assert.That(after["floor"].TopologyRevision, Is.Not.EqualTo(before["floor"].TopologyRevision));
            foreach (string untouched in new[] { "door", "ramp", "start" })
            {
                Assert.That(after[untouched].GlobalId, Is.EqualTo(before[untouched].GlobalId));
                Assert.That(after[untouched].TopologyRevision, Is.EqualTo(before[untouched].TopologyRevision));
            }

            Assert.That(new PrototypeLevelValidator().Validate(_spec, _scenePath).Passed, Is.True);
        }

        [Test]
        public void Build_UnownedObjectInTheScene_IsPreserved()
        {
            Build();
            Scene scene = EditorSceneManager.OpenScene(_scenePath, OpenSceneMode.Single);
            new GameObject("floor");
            EditorSceneManager.SaveScene(scene);
            _spec.Elements = _spec.Elements.Where(element => element.ElementId != "door").ToArray();

            Build();

            Assert.That(scene.GetRootGameObjects().Select(root => root.name),
                Is.EquivalentTo(new[] { "builder-test", "floor" }));
        }

        [Test]
        public void Build_ManualMeshEdit_IsReportedAndPreserved()
        {
            Build();
            Scene scene = EditorSceneManager.OpenScene(_scenePath, OpenSceneMode.Single);
            ProBuilderMesh mesh = FindElement(scene, "floor").GetComponentInChildren<ProBuilderMesh>();
            Vector3[] edited = mesh.positions.Select(position => position * 1.5f).ToArray();
            mesh.positions = edited;
            mesh.ToMesh();
            mesh.Refresh();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Element("floor").Dimensions.x = 12f;

            PrototypeLevelException exception = BuildFails();

            Assert.That(exception.Code, Is.EqualTo(PrototypeLevelException.MANUAL_EDIT_CONFLICT));
            Assert.That(exception.Details, Is.EqualTo(new[] { "floor" }));
            Assert.That(scene.isDirty, Is.False);
            Reload();
            scene = EditorSceneManager.OpenScene(_scenePath, OpenSceneMode.Single);
            Assert.That(FindElement(scene, "floor").GetComponentInChildren<ProBuilderMesh>().positions,
                Is.EqualTo(edited));
        }

        [Test]
        public void Build_DeletedOwnedElement_IsAConflict()
        {
            Build();
            Scene scene = EditorSceneManager.OpenScene(_scenePath, OpenSceneMode.Single);
            UnityEngine.Object.DestroyImmediate(FindElement(scene, "ramp").gameObject);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Assert.That(BuildFails().Details, Is.EqualTo(new[] { "ramp" }));
        }

        [Test]
        public void Colliders_BlockFloorJambsAndRamp_AndLeaveTheDoorwayOpen()
        {
            Build();
            Scene scene = EditorSceneManager.OpenScene(_scenePath, OpenSceneMode.Single);
            Physics.SyncTransforms();
            Transform door = FindElement(scene, "door");

            Assert.That(Hits(scene, new Vector3(0f, 1f, 0f), Vector3.down, out float floorDistance), Is.True);
            Assert.That(floorDistance, Is.EqualTo(1f).Within(0.001f));
            Assert.That(Hits(scene, door.TransformPoint(new Vector3(0f, 1f, -1f)), door.forward, out _), Is.False);
            Assert.That(Hits(scene, door.TransformPoint(new Vector3(0.95f, 2.1f, -1f)), door.forward, out _), Is.False);
            Assert.That(Hits(scene, door.TransformPoint(new Vector3(1.1f, 1f, -1f)), door.forward, out _), Is.True);
            Assert.That(Hits(scene, door.TransformPoint(new Vector3(0f, 2.3f, -1f)), door.forward, out _), Is.True);

            // Yaw -90 turns the ramp's rising +Z side towards -X.
            Assert.That(Hits(scene, new Vector3(29f, 3f, 0f), Vector3.down, out float highDistance), Is.True);
            Assert.That(Hits(scene, new Vector3(31f, 3f, 0f), Vector3.down, out float lowDistance), Is.True);
            Assert.That(3f - highDistance, Is.EqualTo(0.75f).Within(0.001f));
            Assert.That(3f - lowDistance, Is.EqualTo(0.25f).Within(0.001f));

            // Four steps of 0.25 rise and 1 m run, rising along +Z.
            Assert.That(Hits(scene, new Vector3(20f, 3f, -1.5f), Vector3.down, out float firstStep), Is.True);
            Assert.That(Hits(scene, new Vector3(20f, 3f, 1.5f), Vector3.down, out float lastStep), Is.True);
            Assert.That(3f - firstStep, Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(3f - lastStep, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void Commands_AreRegisteredWithPipeline()
        {
            IEnumerable<string> names = CommandRegistry.DiscoverCommands()
                .Where(command => command.Group == "probuilder")
                .Select(command => command.Name);

            Assert.That(names, Is.EquivalentTo(new[] { "status", "build", "inspect", "validate" }));
        }

        private PrototypeBuildResult Build()
        {
            return _builder.Build(_spec, _scenePath, false);
        }

        private PrototypeLevelException BuildFails()
        {
            return Assert.Throws<PrototypeLevelException>(() => Build());
        }

        private Dictionary<string, PrototypeElementReport> Inspect()
        {
            return new PrototypeLevelInspector().Inspect(_scenePath, string.Empty)
                .ToDictionary(element => element.ElementId);
        }

        private PrototypeElementSpec Element(string elementId)
        {
            return _spec.Elements.Single(element => element.ElementId == elementId);
        }

        private void AssertNothingWritten()
        {
            Assert.That(File.Exists(_scenePath), Is.False);
            Assert.That(File.Exists(PrototypeLevelScene.GetMetadataPath(_scenePath)), Is.False);
        }

        private static void Reload()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        private static Transform FindElement(Scene scene, string elementId)
        {
            return scene.GetRootGameObjects().Single().transform.Find(elementId);
        }

        private static bool Hits(Scene scene, Vector3 origin, Vector3 direction, out float distance)
        {
            var ray = new Ray(origin, direction);
            distance = float.PositiveInfinity;
            foreach (Collider collider in scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Collider>()))
            {
                if (collider.Raycast(ray, out UnityEngine.RaycastHit hit, 3f))
                {
                    distance = Mathf.Min(distance, hit.distance);
                }
            }

            return !float.IsPositiveInfinity(distance);
        }
    }
}
#endif
