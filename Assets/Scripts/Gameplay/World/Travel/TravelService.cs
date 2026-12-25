using Cysharp.Threading.Tasks;

namespace SoulsLike.Gameplay.World
{
    public sealed class TravelService
    {
        private readonly IGameOrchestrator _gameOrchestrator;
        private readonly CharacterSpawnService _characterSpawnService;

        public TravelService(
            IGameOrchestrator gameOrchestrator,
            CharacterSpawnService characterSpawnService)
        {
            _gameOrchestrator = gameOrchestrator;
            _characterSpawnService = characterSpawnService;
        }

        // Async, so a rejected request faults the returned task instead of throwing into the caller.
        public async UniTask Travel(GraceId graceId) =>
            await _gameOrchestrator.LoadLevel(_characterSpawnService.PrepareGraceSpawn(graceId));
    }
}
