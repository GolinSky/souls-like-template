using System;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using SoulsLike.Core;
using SoulsLike.Flow;
using SoulsLike.Platform.Scenes;
using UnityEngine;

namespace SoulsLike.Editor.Tests.Scenes
{
    public sealed class GameplayClockTests
    {
        private const float TOLERANCE = 0.0001f;

        private FakeSceneService _sceneService;
        private GameplayClock _clock;

        [SetUp]
        public void SetUp()
        {
            _sceneService = new FakeSceneService();
            _clock = new GameplayClock(_sceneService);
        }

        [Test]
        public void Advance_AddsEveryFrameDelta_StartingAtZero()
        {
            Assert.That(_clock.Now, Is.Zero);

            _clock.Advance(0.25f);
            _clock.Advance(0.5f);

            Assert.That(_clock.Now, Is.EqualTo(0.75f).Within(TOLERANCE));
        }

        [Test]
        public void Advance_DuringSceneLoad_HoldsAndResumesFromTheSameTime()
        {
            _clock.Advance(1f);

            _sceneService.IsLoadingScene = true;
            _clock.Advance(5f);
            Assert.That(_clock.Now, Is.EqualTo(1f).Within(TOLERANCE));

            _sceneService.IsLoadingScene = false;
            _clock.Advance(0.5f);
            Assert.That(_clock.Now, Is.EqualTo(1.5f).Within(TOLERANCE));
        }

        [Test]
        public void Advance_WhilePaused_KeepsRunning()
        {
            CursorLockMode cursorLockState = Cursor.lockState;
            var gameState = new CoreGameOrchestrator(null, null, null, null, null);
            try
            {
                gameState.PauseGame();
                _clock.Advance(0.5f);

                Assert.That(gameState.CurrentGameState, Is.EqualTo(GameState.Paused));
                Assert.That(_clock.Now, Is.EqualTo(0.5f).Within(TOLERANCE));
            }
            finally
            {
                Cursor.lockState = cursorLockState;
            }
        }

        [Test]
        public void Advance_AfterHoursOfPlay_StillCountsShortFrames()
        {
            const float START = 36000f;
            const float FRAME = 0.001f;
            const int FRAMES = 1000;
            _clock.Advance(START);

            for (int frame = 0; frame < FRAMES; frame++)
            {
                _clock.Advance(FRAME);
            }

            Assert.That(_clock.Now - START, Is.EqualTo(FRAME * FRAMES).Within(0.01f));
        }

        private sealed class FakeSceneService : ISceneService
        {
            public event Action<float> OnProgressUpdated;
            public event Action<SceneType> OnSceneChanged;
            public bool IsLoadingScene { get; set; }
            public SceneType CurrentScene => SceneType.Undefined;
            public SceneType DefaultScene => SceneType.Undefined;

            public UniTask LoadScene(SceneType sceneType) => default;
        }
    }
}
