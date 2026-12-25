using System;
using SoulsLike.Gameplay.World;
using SoulsLike.Ui.Base;
using VContainer.Unity;

namespace SoulsLike.Ui.SystemMenu
{
    public class SystemUiController : UiController, IInitializable, ISystemPresenter, ISystemRoute
    {
        private readonly ICoreGameOrchestrator _coreGameOrchestrator;
        private SystemUi _systemUi;

        public event Action CloseRequested;
        public event Action ResumeRequested;
        public event Action OptionsRequested;

        public SystemUiController(
            IUiService uiService,
            ICoreGameOrchestrator coreGameOrchestrator) : base(uiService)
        {
            _coreGameOrchestrator = coreGameOrchestrator;
        }

        public void Initialize()
        {
            _systemUi = CreateUi<SystemUi>();
            _systemUi.Initialize(this);
            _systemUi.Hide();
        }

        public void ResumeGame()
        {
            ResumeRequested?.Invoke();
        }

        public void OpenOptions()
        {
            OptionsRequested?.Invoke();
        }

        public void QuitGame()
        {
            _coreGameOrchestrator.QuitGame();
        }

        public void Show()
        {
            _systemUi.Show();
        }

        public void Hide()
        {
            _systemUi.Hide();
        }
    }
}
