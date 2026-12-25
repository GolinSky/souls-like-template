using Cysharp.Threading.Tasks;
using SoulsLike.Platform.Scenes;

namespace SoulsLike.Flow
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
