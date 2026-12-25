using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using SoulsLike.Core;
using SoulsLike.Gameplay.Characters;
using SoulsLike.Gameplay.World;
using UnityEngine;
using SoulsLike.Ui.Fade;
using VContainer.Unity;

namespace SoulsLike.Flow
{
    public class CoreGameOrchestrator: IInitializable, IStartable, IGameStateNotifier, ICoreGameOrchestrator
    {
        private const float RESPAWN_FADE_DURATION = 0.5f;

        private readonly IGameOrchestrator _gameOrchestrator;
        private readonly ICharacterFactory _characterFactory;
        private readonly CharacterSpawnService _characterSpawnService;
        private readonly IFadeService _fadeService;
        private readonly PlayerSpawnPositionProvider _playerSpawnPositionProvider;
        private Character _character;
        private bool _startsOnGrace;
        private bool _isRespawning;
        public GameState CurrentGameState { get; private set; }
        
        private readonly List<IGameStateObserver> _observers = new();

        public CoreGameOrchestrator(
            IGameOrchestrator gameOrchestrator,
            ICharacterFactory characterFactory,
            CharacterSpawnService characterSpawnService,
            IFadeService fadeService,
            PlayerSpawnPositionProvider playerSpawnPositionProvider)
        {
            _gameOrchestrator = gameOrchestrator;
            _characterFactory = characterFactory;
            _characterSpawnService = characterSpawnService;
            _fadeService = fadeService;
            _playerSpawnPositionProvider = playerSpawnPositionProvider;
        }
        
        public void Initialize()
        {
            SetGameState(GameState.Initialized);
            if (_characterSpawnService.TryGetSpawn(out Vector3 spawnPosition, out _startsOnGrace))
            {
                _character = _characterFactory.CreateCharacter(spawnPosition);
                _characterSpawnService.CommitSpawn();
                return;
            }

            _character = _characterFactory.CreateCharacter(_playerSpawnPositionProvider.SpawnPosition);
        }
        
        public void Start()
        {
            _character.BeginArrival(_startsOnGrace
                ? CharacterArrival.GraceRest
                : CharacterArrival.WorldPosition);

            if (_startsOnGrace)
            {
                SetGameState(GameState.OnGraceSit);
                return;
            }

            SetGameState(GameState.Idle);
        }

     
        public void SetGameState(GameState newState)
        {
            if (CurrentGameState == newState) return;

            Cursor.lockState = newState is not GameState.Idle and not GameState.Blocked
                ? CursorLockMode.None
                : CursorLockMode.Locked;
            CurrentGameState = newState;
            NotifyObservers();
        }

        public void ResumeGame()
        {
            SetGameState(GameState.Idle);
        }
        
        public void PauseGame()
        {
            SetGameState(GameState.Paused);
        }

        public async UniTask PlayGraceUnblock(CancellationToken token)
        {
            SetGameState(GameState.Blocked);
            try
            {
                await _character.PlayGraceUnblock(token);
            }
            finally
            {
                if (CurrentGameState == GameState.Blocked)
                {
                    SetGameState(GameState.Idle);
                }
            }
        }

        public async UniTask OnGraceSit(GraceId graceId, CancellationToken token)
        {
            SetGameState(GameState.Blocked);
            try
            {
                await _character.EnterGraceRest(token);
                token.ThrowIfCancellationRequested();
                _characterSpawnService.SaveLastGrace(graceId);
                SetGameState(GameState.OnGraceSit);
            }
            finally
            {
                if (CurrentGameState == GameState.Blocked)
                {
                    _character.CancelGraceRest();
                    SetGameState(GameState.Idle);
                }
            }
        }

        public async UniTask ExitGraceState(CancellationToken token)
        {
            try
            {
                await _character.ExitGraceRest(token);
            }
            finally
            {
                SetGameState(GameState.Idle);
            }
        }

        public async UniTask RespawnAtLastGrace()
        {
            if (_isRespawning)
            {
                return;
            }

            _isRespawning = true;
            try
            {
                if (!_characterSpawnService.IsLastGraceInCurrentScene)
                {
                    await _fadeService.FadeIn(RESPAWN_FADE_DURATION);
                    await _gameOrchestrator.LoadLevel(_characterSpawnService.PrepareRespawn());
                    return;
                }

                // Read before the fade, so a missing grace fails on a visible screen instead of a black one.
                Vector3 lastGracePosition = _characterSpawnService.GetLastGracePosition();
                await _fadeService.FadeIn(RESPAWN_FADE_DURATION);

                _character.CompleteDeathAnimation();
                SetGameState(GameState.Ended);
                _character.SetPosition(lastGracePosition);
                _characterSpawnService.SaveCurrentPosition(lastGracePosition);

                await UniTask.NextFrame(PlayerLoopTiming.LastUpdate);

                await _fadeService.FadeOut(RESPAWN_FADE_DURATION);

                SetGameState(GameState.Idle);
            }
            finally
            {
                _isRespawning = false;
            }
        }

        public void QuitGame()
        {
            if (CurrentGameState != GameState.OnGraceSit)
            {
                _characterSpawnService.SaveCurrentPosition(_character.transform.position);
            }

            _gameOrchestrator.LoadMenu().Forget();
        }

        public void RegisterObserver(IGameStateObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void UnregisterObserver(IGameStateObserver observer)
        {
            if (_observers.Contains(observer))
            {
                _observers.Remove(observer);
            }
        }

        public void NotifyObservers()
        {
            foreach (IGameStateObserver observer in _observers.ToArray())
            {
                observer.OnGameStateChanged(CurrentGameState);
            }
        }
    }
}
