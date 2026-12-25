using Cysharp.Threading.Tasks;
using SoulsLike.Ui.Base;

namespace SoulsLike.Ui.Fade
{
    /// <summary>Each fade completes once. A fade that is replaced or destroyed cancels its task.</summary>
    public interface IFadeService
    {
        UniTask FadeIn(float duration);
        UniTask FadeOut(float duration);
        UniTask FadeInOut(float duration, float pauseDuration);
    }

    public class FadeService : IFadeService
    {
        private readonly IUiService _uiService;
        private FadeUi _fadeUi;

        public FadeService(IUiService uiService)
        {
            _uiService = uiService;
        }

        public UniTask FadeIn(float duration) => GetFadeUi().FadeIn(duration);

        public UniTask FadeOut(float duration) => GetFadeUi().FadeOut(duration);

        public UniTask FadeInOut(float duration, float pauseDuration) =>
            GetFadeUi().FadeInOut(duration, pauseDuration);

        private FadeUi GetFadeUi()
        {
            if (_fadeUi == null)
            {
                _fadeUi = _uiService.CreateUi<FadeUi>();
                _uiService.MarkUiAsOverlay(_fadeUi);
            }

            return _fadeUi;
        }
    }
}
