using NUnit.Framework;
using SoulsLike.Ui.Base;
using UnityEngine;

namespace SoulsLike.Editor.Tests.Ui
{
    public sealed class ReferenceResolutionFitterTests
    {
        private RectTransform _root;
        private RectTransform _content;

        [SetUp]
        public void SetUp()
        {
            _root = (RectTransform)new GameObject("Root", typeof(RectTransform)).transform;
            _content = (RectTransform)new GameObject("Content", typeof(RectTransform)).transform;
            _content.SetParent(_root, false);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root.gameObject);
        }

        [TestCase(1920f, 1080f, 1f)]
        [TestCase(960f, 1080f, 0.5f)]
        [TestCase(3840f, 1080f, 1f)]
        public void Fit_ScalesToTheTighterAxis(float rootWidth, float rootHeight, float expectedScale)
        {
            _root.sizeDelta = new Vector2(rootWidth, rootHeight);

            ReferenceResolutionFitter.Fit(_content, _root);

            Assert.That(_content.localScale.x, Is.EqualTo(expectedScale).Within(0.0001f));
            Assert.That(_content.rect.size, Is.EqualTo(new Vector2(1920f, 1080f)));
        }

        [Test]
        public void Fit_MissingContentRoot_Fails()
        {
            Assert.That(() => ReferenceResolutionFitter.Fit(null, _root), Throws.Exception);
        }
    }
}
