using Cysharp.Threading.Tasks;
using DG.Tweening;
using MPUIKIT;
using SoulsLike.Ui.Base;
using UnityEngine;

namespace SoulsLike.Ui.Fade
{
    public class FadeUi : BaseUi
    {
        [SerializeField] private MPImage fadeImage;

        private Tween _fadeTween;
        private UniTaskCompletionSource _fadeCompletion;

        public UniTask FadeIn(float duration)
        {
            BeginFade(0f);
            return PlayFade(fadeImage.DOFade(1f, duration), false);
        }

        public UniTask FadeOut(float duration)
        {
            BeginFade(1f);
            return PlayFade(fadeImage.DOFade(0f, duration), true);
        }

        public UniTask FadeInOut(float duration, float pauseDuration)
        {
            BeginFade(0f);
            return PlayFade(
                DOTween.Sequence()
                    .Append(fadeImage.DOFade(1f, duration))
                    .AppendInterval(pauseDuration)
                    .Append(fadeImage.DOFade(0f, duration)),
                true);
        }

        private void OnDestroy()
        {
            CancelFade();
        }

        private void BeginFade(float startAlpha)
        {
            CancelFade();
            Show();
            SetFadeAlpha(startAlpha);
        }

        private UniTask PlayFade(Tween tween, bool hideOnComplete)
        {
            var completion = new UniTaskCompletionSource();
            SetFade(
                tween.OnComplete(() =>
                {
                    SetFade(null, null);
                    if (hideOnComplete)
                    {
                        Hide();
                    }

                    completion.TrySetResult();
                }),
                completion);
            return completion.Task;
        }

        private void CancelFade()
        {
            Tween tween = _fadeTween;
            UniTaskCompletionSource completion = _fadeCompletion;
            SetFade(null, null);
            tween?.Kill();
            completion?.TrySetCanceled();
        }

        private void SetFade(Tween tween, UniTaskCompletionSource completion)
        {
            _fadeTween = tween;
            _fadeCompletion = completion;
        }

        private void SetFadeAlpha(float alpha)
        {
            Color color = fadeImage.color;
            color.a = alpha;
            fadeImage.color = color;
        }
    }
}
