using System.Threading;
using Cysharp.Threading.Tasks;
using SoulsLike.Core;
using SoulsLike.Gameplay.World;

namespace SoulsLike.Gameplay.World
{
    public interface ICoreGameOrchestrator
    {
        GameState CurrentGameState { get; }
        void ResumeGame();
        void PauseGame();
        UniTask PlayGraceUnblock(CancellationToken token);
        UniTask OnGraceSit(GraceId graceId, CancellationToken token);
        UniTask ExitGraceState(CancellationToken token);
        UniTask RespawnAtLastGrace();
        void QuitGame();
    }
}
