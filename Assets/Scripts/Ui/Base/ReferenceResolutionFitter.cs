using UnityEngine;

namespace SoulsLike.Ui.Base
{
    /// <summary>Scales a full-screen layout authored at 1920x1080 to fit its root.</summary>
    public static class ReferenceResolutionFitter
    {
        private const float REFERENCE_WIDTH = 1920f;
        private const float REFERENCE_HEIGHT = 1080f;

        public static void Fit(RectTransform content, RectTransform root)
        {
            content.anchorMin = new Vector2(0.5f, 0.5f);
            content.anchorMax = new Vector2(0.5f, 0.5f);
            content.pivot = new Vector2(0.5f, 0.5f);
            content.anchoredPosition = Vector2.zero;
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, REFERENCE_WIDTH);
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, REFERENCE_HEIGHT);

            Rect rootRect = root.rect;
            float scale = Mathf.Min(
                rootRect.width / REFERENCE_WIDTH,
                rootRect.height / REFERENCE_HEIGHT);
            content.localScale = Vector3.one * scale;
        }
    }
}
