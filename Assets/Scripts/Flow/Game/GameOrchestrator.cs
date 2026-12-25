using Cysharp.Threading.Tasks;
using UnityEngine;
using SoulsLike.Gameplay.World;
using SoulsLike.Platform.Input;
using SoulsLike.Platform.Scenes;
using VContainer.Unity;

namespace SoulsLike.Flow
{
    public class GameOrchestrator: IGameOrchestrator, IInitializable
    {
        private readonly ISceneService _sceneService;
        private readonly IInputService _inputService;

        public GameOrchestrator(ISceneService sceneService, IInputService inputService)
        {
            _sceneService = sceneService;
            _inputService = inputService;
        }

        public void Initialize()
        {
            LoadMenu().Forget();
        }

        public async UniTaskVoid LoadMenu()
        {
            await _sceneService.LoadScene(SceneType.MainMenu);
        }

        public async UniTask LoadLevel(SceneType sceneType)
        {
            await _sceneService.LoadScene(sceneType);
        }

        public void ExitGame()
        {
            Application.Quit();
        }
    }
}
