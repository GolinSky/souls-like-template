using UnityEngine;
using UnityEngine.UI;

namespace SoulsLike.Platform.PreviewRender
{
    public interface IPreviewRenderService
    {
        void SetupPreview<T>(RawImage targetImage, T previewSource) where T : Component, IPreviewTarget;

        /// <summary>
        /// Clears the current preview.
        /// </summary>
        void ClearPreview();
    }
}
