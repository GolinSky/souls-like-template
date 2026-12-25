namespace SoulsLike.Platform.PreviewRender
{
    /// <summary>
    /// A component the preview can clone and show.
    /// </summary>
    public interface IPreviewTarget
    {
        void SetGrounded(bool isGrounded);
    }
}
