using SoulsLike.Core;
using UnityEngine;
using VContainer.Unity;

namespace SoulsLike.Platform.Scenes
{
    /// <summary>Adds up frame deltas except while a scene loads. Opening the menu does not stop it.</summary>
    public sealed class GameplayClock : IGameplayClock, ITickable
    {
        private readonly ISceneService _sceneService;

        // A float sum would lose short frames after hours of play.
        private double _elapsedSeconds;

        public float Now { get; private set; }

        public GameplayClock(ISceneService sceneService)
        {
            _sceneService = sceneService;
        }

        public void Tick()
        {
            Advance(Time.deltaTime);
        }

        public void Advance(float deltaTime)
        {
            if (_sceneService.IsLoadingScene)
            {
                return;
            }

            _elapsedSeconds += deltaTime;
            Now = (float)_elapsedSeconds;
        }
    }
}
