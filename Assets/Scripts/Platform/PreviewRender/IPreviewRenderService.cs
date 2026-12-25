using UnityEngine.UI;
using SoulsLike.Gameplay.Animation;

namespace SoulsLike.Platform.PreviewRender
{
    public interface IPreviewRenderService
    {
        void SetupPreview(RawImage targetImage, AnimatorComponent animatorComponent);

        /// <summary>
        /// Clears the current preview.
        /// </summary>
        void ClearPreview();
    }
}
