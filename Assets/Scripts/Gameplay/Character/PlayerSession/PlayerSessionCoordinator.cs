using System;
using Cysharp.Threading.Tasks;
using SoulsLike.Core;
using SoulsLike.Gameplay.Combat;
using SoulsLike.Gameplay.Entities;
using SoulsLike.Gameplay.World;
using SoulsLike.Platform.Cameras;
using SoulsLike.Platform.Input;
using VContainer.Unity;

namespace SoulsLike.Gameplay.Characters
{
    /// <summary>Owns local input, targeting, interaction, death, and rest binding for one actor, and ticks that actor.</summary>
    public sealed class PlayerSessionCoordinator : IInitializable, IPostTickable, IGameStateObserver, IDisposable
    {
        private readonly Character _character;
        private readonly HealthComponent _healthComponent;
        private readonly CharacterActionCoordinator _actionCoordinator;
        private readonly IInputService _inputService;
        private readonly ITargetingService _targetingService;
        private readonly ICameraService _cameraService;
        private readonly IGameStateNotifier _gameStateNotifier;
        private readonly InteractionController _interactionController;
        private readonly ICoreGameOrchestrator _coreGameOrchestrator;

        private GameState _currentGameState;
        private CharacterInput _pendingInput;
        private bool _hasPendingInput;

        public PlayerSessionCoordinator(
            Character character,
            HealthComponent healthComponent,
            CharacterActionCoordinator actionCoordinator,
            IInputService inputService,
            ITargetingService targetingService,
            ICameraService cameraService,
            IGameStateNotifier gameStateNotifier,
            InteractionController interactionController,
            ICoreGameOrchestrator coreGameOrchestrator)
        {
            _character = character;
            _healthComponent = healthComponent;
            _actionCoordinator = actionCoordinator;
            _inputService = inputService;
            _targetingService = targetingService;
            _cameraService = cameraService;
            _gameStateNotifier = gameStateNotifier;
            _interactionController = interactionController;
            _coreGameOrchestrator = coreGameOrchestrator;
        }

        public PlayerSessionSnapshot Snapshot => new PlayerSessionSnapshot(
            _character.CameraTarget,
            _character.IsGrounded,
            _character.VerticalVelocity,
            CanReadGameplayInput(),
            _currentGameState == GameState.Paused,
            _currentGameState == GameState.Idle,
            _currentGameState == GameState.Idle
            && _healthComponent.Stats.IsAlive
            && !_character.IsInputBlocked);

        public void Initialize()
        {
            _currentGameState = _gameStateNotifier.CurrentGameState;
            _gameStateNotifier.RegisterObserver(this);
            _healthComponent.Model.OnDied += HandleDied;
            _character.OnDeathAnimationCompleted += HandleDeathAnimationCompleted;
        }

        public void Dispose()
        {
            ClearInput();
            _gameStateNotifier.UnregisterObserver(this);
            _healthComponent.Model.OnDied -= HandleDied;
            _character.OnDeathAnimationCompleted -= HandleDeathAnimationCompleted;
        }

        public void OnGameStateChanged(GameState newState)
        {
            _currentGameState = newState;
            if (newState == GameState.Ended) ClearLockOn();
            if (newState is GameState.OnGraceSit or GameState.Ended)
            {
                _character.RestoreAtGrace();
            }
        }

        public void Submit(in CharacterInputFrame frame)
        {
            if (!CanReadGameplayInput())
            {
                ClearInput();
                return;
            }

            if (_currentGameState == GameState.Paused)
            {
                _interactionController.ClearTarget();
                SetPendingInput(_actionCoordinator.BuildMovementOnly(frame));
                return;
            }

            if (!_character.IsInLadderOperation)
            {
                HandleLockOnInput();
                _interactionController.Tick();
            }
            else
            {
                _interactionController.ClearTarget();
            }

            SetPendingInput(_actionCoordinator.BuildInput(frame));
        }

        /// <summary>Consumes one submitted frame and ticks the actor after local input has updated.</summary>
        public void PostTick()
        {
            if (!_hasPendingInput) return;

            CharacterInput input = _pendingInput;
            _hasPendingInput = false;
            GameState gameState = _gameStateNotifier.CurrentGameState;
            if (!_healthComponent.Stats.IsAlive
                || (_character.IsInputBlocked && !_character.IsInLadderOperation)
                || (gameState != GameState.Idle && gameState != GameState.Paused))
            {
                return;
            }

            if (gameState == GameState.Paused)
            {
                if (_character.IsInLadderOperation) return;
                input = new CharacterInput(input.MoveInput, input.CameraYaw, false, false, false, false);
            }

            _character.Tick(input);
        }

        public void ClearInput()
        {
            _interactionController.ClearTarget();
            _actionCoordinator.Clear();
            _hasPendingInput = false;
        }

        private void SetPendingInput(in CharacterInput input)
        {
            _pendingInput = input;
            _hasPendingInput = true;
        }

        private bool CanReadGameplayInput()
        {
            return _healthComponent.Stats.IsAlive
                && (!_character.IsInputBlocked || _character.IsInLadderOperation)
                && (_currentGameState == GameState.Idle || _currentGameState == GameState.Paused);
        }

        private void HandleLockOnInput()
        {
            if (_inputService.WasUiBackConsumedThisFrame) return;
            if (_targetingService.IsLockedOn
                && !_targetingService.IsCurrentTargetValid(_character.transform.position))
            {
                ClearLockOn();
            }

            if (!_inputService.CharacterActions.LockOn.WasPressedThisFrame()) return;
            if (_targetingService.IsLockedOn)
            {
                ClearLockOn();
                return;
            }

            if (_targetingService.TryAcquireTarget(_character.transform.position)
                && _targetingService.TryGetCurrentTarget(out TargetingSnapshot snapshot))
            {
                _character.SetLockOnTarget(true, snapshot.EntityId);
                _cameraService.SetLockOnTarget(snapshot.EntityId);
            }
            else
            {
                _cameraService.RecenterCamera();
            }
        }

        private void ClearLockOn()
        {
            _targetingService.ClearTarget();
            _character.SetLockOnTarget(false, null);
            _cameraService.ClearLockOnTarget();
        }

        private void HandleDied(long sourceEntityId)
        {
            _character.PlayDeath();
        }

        private void HandleDeathAnimationCompleted()
        {
            _coreGameOrchestrator.RespawnAtLastGrace().Forget();
        }
    }
}
