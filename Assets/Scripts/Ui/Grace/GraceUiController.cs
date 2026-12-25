using System;
using Cysharp.Threading.Tasks;
using SoulsLike.Core;
using SoulsLike.Gameplay.World;
using SoulsLike.Platform.Input;
using SoulsLike.Ui.Base;
using SoulsLike.Ui.Fade;
using SoulsLike.Ui.LevelUp;
using SoulsLike.Ui.Navigation;
using SoulsLike.Ui.Travel;
using VContainer.Unity;

namespace SoulsLike.Ui.Grace
{
    public sealed class GraceUiController : UiController,
        IInitializable,
        ITickable,
        IDisposable,
        IGameStateObserver,
        IGraceUiPresenter,
        IGraceRouteNavigation
    {
        private const float FADE_DURATION = 0.5f;
        private const float FADE_PAUSE_DURATION = 0.5f;

        private readonly GraceSystem _graceSystem;
        private readonly IGameStateNotifier _gameStateNotifier;
        private readonly IFadeService _fadeService;
        private readonly ITravelRoute _travelRoute;
        private readonly ILevelUpRoute _levelUpRoute;
        private readonly IInputService _inputService;

        private GraceUi _view;
        private UiRouteStack _routeStack;
        private bool _isOnGraceSit;
        private bool _isLeaving;
        private bool _isGraceUiReady;

        public GraceUiController(
            IUiService uiService,
            GraceSystem graceSystem,
            IGameStateNotifier gameStateNotifier,
            IFadeService fadeService,
            ITravelRoute travelRoute,
            ILevelUpRoute levelUpRoute,
            IInputService inputService)
            : base(uiService)
        {
            _graceSystem = graceSystem;
            _gameStateNotifier = gameStateNotifier;
            _fadeService = fadeService;
            _travelRoute = travelRoute;
            _levelUpRoute = levelUpRoute;
            _inputService = inputService;
        }

        public void Initialize()
        {
            _view = CreateUi<GraceUi>();
            _view.AssignPresenter(this);
            _routeStack = new UiRouteStack(_view.Show, _view.Hide);
            _travelRoute.CloseRequested += HandleTravelCloseRequested;
            _levelUpRoute.CloseRequested += HandleLevelUpCloseRequested;
            _gameStateNotifier.RegisterObserver(this);
            OnGameStateChanged(_gameStateNotifier.CurrentGameState);
        }

        public void Dispose()
        {
            _travelRoute.CloseRequested -= HandleTravelCloseRequested;
            _levelUpRoute.CloseRequested -= HandleLevelUpCloseRequested;
            _gameStateNotifier.UnregisterObserver(this);
        }

        public void OpenTravel()
        {
            OpenRoute(_travelRoute);
        }

        public void OpenLevelUp()
        {
            OpenRoute(_levelUpRoute);
        }

        public void Tick()
        {
            if (!_isOnGraceSit || _isLeaving || !_isGraceUiReady || !_inputService.UiBackAction.WasPressedThisFrame())
            {
                return;
            }

            _inputService.ConsumeUiBack();
            if (_routeStack.HasOpenRoutes)
            {
                _routeStack.CloseTop();
                return;
            }

            Leave();
        }

        public void Leave()
        {
            if (_isLeaving || !_isGraceUiReady)
            {
                return;
            }

            _isLeaving = true;
            _view.Hide();
            _graceSystem.ExitGraceState();
        }

        public void OnGameStateChanged(GameState newState)
        {
            if (newState == GameState.OnGraceSit)
            {
                _isOnGraceSit = true;
                _isLeaving = false;
                _isGraceUiReady = false;
                _view.Hide();
                ShowGraceUiAfterFade().Forget();

                return;
            }

            if (_isOnGraceSit)
            {
                _isOnGraceSit = false;
            }

            _isLeaving = false;
            _isGraceUiReady = false;

            _routeStack.CloseAll();
            _view.Hide();
        }

        private void OpenRoute(IGraceRoute route)
        {
            _routeStack.Open(route);
        }

        private void HandleTravelCloseRequested()
        {
            CloseRoute();
        }

        private void HandleLevelUpCloseRequested()
        {
            CloseRoute();
        }

        private void CloseRoute()
        {
            _routeStack.CloseTop();
        }

        private async UniTask ShowGraceUiAfterFade()
        {
            await _fadeService.FadeInOut(FADE_DURATION, FADE_PAUSE_DURATION);
            if (_isOnGraceSit && !_isLeaving && !_routeStack.HasOpenRoutes)
            {
                _isGraceUiReady = true;
                _view.Show();
            }
        }
    }
}
