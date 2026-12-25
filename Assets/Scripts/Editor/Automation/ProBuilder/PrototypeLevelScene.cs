#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>
    /// One owned prototype scene, opened next to whatever is already loaded and closed again on dispose.
    /// A scene that was already open stays open.
    /// </summary>
    public sealed class PrototypeLevelScene : IDisposable
    {
        public const string SCENE_FOLDER = "Assets/Prototypes/ProBuilder/Scenes";
        public const string METADATA_FOLDER = "Assets/Prototypes/ProBuilder/Metadata";

        private readonly Scene _previousActiveScene;
        private readonly bool _closeOnDispose;

        public Scene Scene { get; }
        public string Path { get; }
        public PrototypeLevelOwnership Ownership { get; }

        private PrototypeLevelScene(string path, Scene scene, bool closeOnDispose, PrototypeLevelOwnership ownership)
        {
            Path = path;
            Scene = scene;
            Ownership = ownership;
            _closeOnDispose = closeOnDispose;
            _previousActiveScene = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(scene);
        }

        /// <summary>
        /// True when the scene and its ownership record exist, false when neither does.
        /// Refuses every other target: outside the folder, not generated, or owned by another spec.
        /// </summary>
        public static bool Exists(string scenePath, string specId)
        {
            RequireScope(scenePath);
            string metadataPath = GetMetadataPath(scenePath);
            var ownership = AssetDatabase.LoadAssetAtPath<PrototypeLevelOwnership>(metadataPath);
            bool sceneExists = AssetDatabase.AssetPathExists(scenePath);
            if (sceneExists != (ownership != null))
            {
                throw new PrototypeLevelException(PrototypeLevelException.TARGET_OUT_OF_SCOPE,
                    $"'{scenePath}' and its ownership record '{metadataPath}' must exist together");
            }

            if (sceneExists && ownership.SpecId != specId)
            {
                throw new PrototypeLevelException(PrototypeLevelException.TARGET_OUT_OF_SCOPE,
                    $"'{scenePath}' is owned by spec '{ownership.SpecId}', not '{specId}'");
            }

            return sceneExists;
        }

        public static PrototypeLevelScene Open(string scenePath)
        {
            RequireScope(scenePath);
            var ownership = AssetDatabase.LoadAssetAtPath<PrototypeLevelOwnership>(GetMetadataPath(scenePath));
            if (ownership == null)
            {
                throw new PrototypeLevelException(PrototypeLevelException.TARGET_OUT_OF_SCOPE,
                    $"'{scenePath}' has no ownership record");
            }

            Scene scene = SceneManager.GetSceneByPath(scenePath);
            bool alreadyLoaded = scene.isLoaded;
            if (!alreadyLoaded)
            {
                scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            }

            return new PrototypeLevelScene(scenePath, scene, !alreadyLoaded, ownership);
        }

        /// <summary>
        /// Unity cannot add a new scene next to an untitled one, so an untitled scene is replaced;
        /// the builder has already refused to run with unsaved changes.
        /// </summary>
        public static PrototypeLevelScene Create(string scenePath)
        {
            RequireScope(scenePath);
            bool hasUntitledScene = Enumerable.Range(0, SceneManager.sceneCount)
                .Any(index => string.IsNullOrEmpty(SceneManager.GetSceneAt(index).path));
            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene, hasUntitledScene ? NewSceneMode.Single : NewSceneMode.Additive);
            var ownership = ScriptableObject.CreateInstance<PrototypeLevelOwnership>();
            return new PrototypeLevelScene(scenePath, scene, !hasUntitledScene, ownership);
        }

        public static string GetMetadataPath(string scenePath)
        {
            return $"{METADATA_FOLDER}/{System.IO.Path.GetFileNameWithoutExtension(scenePath)}.asset";
        }

        public GameObject Find(string globalId)
        {
            GlobalObjectId.TryParse(globalId, out GlobalObjectId id);
            return GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id) as GameObject;
        }

        /// <summary>Object ids are only valid once this has run.</summary>
        public void SaveScene()
        {
            Directory.CreateDirectory(SCENE_FOLDER);
            if (!EditorSceneManager.SaveScene(Scene, Path))
            {
                throw new PrototypeLevelException(PrototypeLevelException.SAVE_FAILED, $"Unity did not save '{Path}'");
            }
        }

        public void SaveOwnership()
        {
            if (!AssetDatabase.Contains(Ownership))
            {
                Directory.CreateDirectory(METADATA_FOLDER);
                AssetDatabase.Refresh();
                AssetDatabase.CreateAsset(Ownership, GetMetadataPath(Path));
            }

            EditorUtility.SetDirty(Ownership);
            AssetDatabase.SaveAssetIfDirty(Ownership);
        }

        public void Dispose()
        {
            if (_previousActiveScene.IsValid() && _previousActiveScene.isLoaded)
            {
                SceneManager.SetActiveScene(_previousActiveScene);
            }

            if (_closeOnDispose)
            {
                EditorSceneManager.CloseScene(Scene, true);
            }
        }

        private static void RequireScope(string scenePath)
        {
            string folder = System.IO.Path.GetDirectoryName(scenePath).Replace('\\', '/');
            if (folder != SCENE_FOLDER || System.IO.Path.GetExtension(scenePath) != ".unity")
            {
                throw new PrototypeLevelException(PrototypeLevelException.TARGET_OUT_OF_SCOPE,
                    $"'{scenePath}' is not a .unity file directly inside '{SCENE_FOLDER}'");
            }
        }
    }
}
#endif
