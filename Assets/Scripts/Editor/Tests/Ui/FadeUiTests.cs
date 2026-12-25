using Cysharp.Threading.Tasks;
using DG.Tweening;
using MPUIKIT;
using NUnit.Framework;
using SoulsLike.Ui.Fade;
using UnityEditor;
using UnityEngine;

namespace SoulsLike.Editor.Tests.Ui
{
    public sealed class FadeUiTests
    {
        private const string PREFAB_PATH = "Assets/Prefabs/Ui/Fade/FadeUi.prefab";
        private const float DURATION = 1f;

        private FadeUi _fadeUi;

        [SetUp]
        public void SetUp()
        {
            _fadeUi = Object.Instantiate(AssetDatabase.LoadAssetAtPath<FadeUi>(PREFAB_PATH));
        }

        [TearDown]
        public void TearDown()
        {
            DOTween.KillAll();
            Object.DestroyImmediate(_fadeUi.gameObject);
        }

        [Test]
        public void ReplacedFade_CancelsItsAwaiterAndLeavesTheNewFadePending()
        {
            UniTask replaced = _fadeUi.FadeIn(DURATION);

            UniTask current = _fadeUi.FadeOut(DURATION);

            Assert.That(replaced.Status, Is.EqualTo(UniTaskStatus.Canceled));
            Assert.That(current.Status, Is.EqualTo(UniTaskStatus.Pending));
        }

        [Test]
        public void CompletedFade_SucceedsAndStaysSucceededWhenReplaced()
        {
            UniTask completed = _fadeUi.FadeOut(DURATION);

            DOTween.CompleteAll();

            Assert.That(completed.Status, Is.EqualTo(UniTaskStatus.Succeeded));
            Assert.That(_fadeUi.IsHidden, Is.True);
            _ = _fadeUi.FadeIn(DURATION);
            Assert.That(completed.Status, Is.EqualTo(UniTaskStatus.Succeeded));
        }

        [Test]
        public void FadeIn_TweensTheImageAlphaToOpaque()
        {
            MPImage image = _fadeUi.GetComponentInChildren<MPImage>(true);

            _ = _fadeUi.FadeIn(DURATION);

            Assert.That(image.color, Is.EqualTo(new Color(0f, 0f, 0f, 0f)));
            Assert.That(DOTween.IsTweening(image), Is.True);
            DOTween.CompleteAll();
            Assert.That(image.color, Is.EqualTo(new Color(0f, 0f, 0f, 1f)));
        }
    }
}
