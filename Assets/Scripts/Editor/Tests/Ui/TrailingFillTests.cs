using NUnit.Framework;
using SoulsLike.Ui.Base;
using SoulsLike.Ui.PlayerHud;
using UnityEngine;

namespace SoulsLike.Editor.Tests.Ui
{
    public sealed class TrailingFillTests
    {
        private const float STEP = 0.1f;

        [Test]
        public void Tick_TrailingFillFollowsTheCurrentFillLater()
        {
            var fill = new TrailingFill();
            fill.SetTarget(50f, 100f);

            fill.Tick(STEP);

            Assert.That(fill.Current, Is.LessThan(1f));
            Assert.That(fill.Trailing, Is.EqualTo(1f));
            Tick(fill, 5f);
            Assert.That(fill.Current, Is.EqualTo(0.5f));
            Assert.That(fill.Trailing, Is.EqualTo(0.5f));
        }

        [Test]
        public void Reset_DropsPendingFills()
        {
            var fill = new TrailingFill();
            fill.SetTarget(0f, 100f);
            fill.Tick(STEP);

            fill.Reset();
            Tick(fill, 5f);

            Assert.That(fill.Current, Is.EqualTo(1f));
            Assert.That(fill.Trailing, Is.EqualTo(1f));
        }

        [Test]
        public void PlayerHudStatBar_MissingImage_Fails()
        {
            var bar = new PlayerHudUi.StatBar();

            Assert.That(() => bar.TickAnimation(STEP), Throws.Exception);
        }

        private static void Tick(TrailingFill fill, float seconds)
        {
            for (float elapsed = 0f; elapsed < seconds; elapsed += STEP)
            {
                fill.Tick(STEP);
            }
        }
    }
}
