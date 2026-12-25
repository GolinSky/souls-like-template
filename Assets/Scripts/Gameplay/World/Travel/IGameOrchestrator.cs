using Cysharp.Threading.Tasks;
using SoulsLike.Platform.Scenes;

namespace SoulsLike.Gameplay.World
{
    /// <summary>
    /// Main Orchestrator
    /// </summary>
    public interface IGameOrchestrator 
    {
        UniTask LoadLevel(SceneType sceneType);
        UniTaskVoid LoadMenu();
        void ExitGame();
    }
}
