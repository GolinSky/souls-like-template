using DG.Tweening;
using NUnit.Framework;
using SoulsLike.Platform.Cameras;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;

namespace SoulsLike.Editor.Tests.Targeting
{
    public sealed class CameraServiceLockOnTests
    {
        private const string RIG_PATH = "Assets/Prefabs/View/Camera/Gameplay Camera.prefab";
        private const string CAMERA_DATA_PATH = "Assets/Settings/Data/CameraData.asset";

        private static readonly CameraLockOnTarget Target = new(7, new Vector3(0f, 0f, 4f), new Vector3(0f, 1f, 4f));

        private GameObject _root;
        private CameraService _cameraService;
        private CinemachineCamera _cinemachineCamera;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("CameraServiceLockOn");
            _cinemachineCamera = Object.Instantiate(
                AssetDatabase.LoadAssetAtPath<GameObject>(RIG_PATH), _root.transform)
                .GetComponentInChildren<CinemachineCamera>(true);
            _cameraService = _root.AddComponent<CameraService>();
            var serialized = new SerializedObject(_cameraService);
            serialized.FindProperty("targetCamera").objectReferenceValue = _root.AddComponent<Camera>();
            serialized.FindProperty("cinemachineCamera").objectReferenceValue = _cinemachineCamera;
            serialized.FindProperty("cinemachineThirdPersonFollow").objectReferenceValue =
                _cinemachineCamera.GetComponent<CinemachineThirdPersonFollow>();
            serialized.ApplyModifiedPropertiesWithoutUndo();

            // No input service: a lock-on update must not read the look device.
            _cameraService.Construct(
                null,
                AssetDatabase.LoadAssetAtPath<CameraData>(CAMERA_DATA_PATH),
                new Platform.Settings.SettingsService(null, null, null, null, null));
            _cameraService.SetTarget(_root.transform);
        }

        [TearDown]
        public void TearDown()
        {
            DOTween.KillAll();
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void UpdateRotation_WithTarget_KeepsTheLockOn()
        {
            _cameraService.SetLockOnTarget(Target);

            _cameraService.UpdateRotation(Vector2.zero, Target);

            Assert.That(_cinemachineCamera.LookAt, Is.Not.Null);
        }

        [Test]
        public void UpdateRotation_WithoutTarget_ReleasesTheLockOn()
        {
            _cameraService.SetLockOnTarget(Target);

            _cameraService.UpdateRotation(Vector2.zero, null);

            Assert.That(_cinemachineCamera.LookAt == null, Is.True);
        }
    }
}
