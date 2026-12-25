using System;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using SoulsLike.Core;
using SoulsLike.Flow;
using SoulsLike.Gameplay.World;
using SoulsLike.Platform.Scenes;
using SoulsLike.Ui.Fade;
using UnityEditor;

namespace SoulsLike.Editor.Tests.Spawn
{
    public sealed class CoreGameOrchestratorRespawnTests
    {
        private const string LOCATION_DATA_PATH = "Assets/Settings/Data/LocationData.asset";

        [Test]
        public void RespawnAtLastGrace_GraceInAnotherScene_LoadsThatSceneAtTheGrace()
        {
            LocationData locationData = AssetDatabase.LoadAssetAtPath<LocationData>(LOCATION_DATA_PATH);
            var spawnService = new CharacterSpawnService(
                new EmptySaveService(),
                locationData,
                new FakeSceneService { CurrentScene = SceneType.DefaultLocation });
            var gameOrchestrator = new FakeGameOrchestrator();
            var orchestrator = new CoreGameOrchestrator(
                gameOrchestrator, null, spawnService, new InstantFadeService(), null);
            GraceId lastGrace = new CharacterSpawnData().LastGraceId;

            UniTask respawn = orchestrator.RespawnAtLastGrace();

            Assert.That(respawn.Status, Is.EqualTo(UniTaskStatus.Succeeded));
            Assert.That(gameOrchestrator.LoadedLevel, Is.EqualTo(locationData.GetLocation(lastGrace).Id));
            Assert.That(spawnService.TryGetPendingGrace(out GraceId pendingGrace), Is.True);
            Assert.That(pendingGrace, Is.EqualTo(lastGrace));
        }

        private sealed class InstantFadeService : IFadeService
        {
            public UniTask FadeIn(float duration) => UniTask.CompletedTask;
            public UniTask FadeOut(float duration) => UniTask.CompletedTask;
            public UniTask FadeInOut(float duration, float pauseDuration) => UniTask.CompletedTask;
        }

        private sealed class FakeGameOrchestrator : IGameOrchestrator
        {
            public SceneType LoadedLevel { get; private set; } = SceneType.Undefined;

            public UniTask LoadLevel(SceneType sceneType)
            {
                LoadedLevel = sceneType;
                return UniTask.CompletedTask;
            }

            public UniTaskVoid LoadMenu() => default;

            public void ExitGame()
            {
            }
        }

        private sealed class EmptySaveService : ISaveService
        {
            public bool Exists(string fileName) => false;

            public void Save<T>(string fileName, T data)
            {
            }

            public T Load<T>(string fileName) => default;

            public void Delete(string fileName)
            {
            }
        }

        private sealed class FakeSceneService : ISceneService
        {
            public event Action<float> OnProgressUpdated;
            public event Action<SceneType> OnSceneChanged;
            public bool IsLoadingScene => false;
            public SceneType CurrentScene { get; set; }
            public SceneType DefaultScene => SceneType.Workshop;

            public UniTask LoadScene(SceneType sceneType) => default;
        }
    }
}
