using System;
using Cysharp.Threading.Tasks;

namespace SoulsLike.Platform.Scenes
{
    public interface ISceneService 
    {
        event Action<float> OnProgressUpdated;
        event Action<SceneType> OnSceneChanged;
        UniTask LoadScene(SceneType sceneType);
        bool IsLoadingScene { get; }
        SceneType CurrentScene { get; }
        SceneType DefaultScene { get; }
    }
}
