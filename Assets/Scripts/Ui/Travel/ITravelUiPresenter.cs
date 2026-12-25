using SoulsLike.Gameplay.World;
using SoulsLike.Platform.Scenes;

namespace SoulsLike.Ui.Travel
{
    public interface ITravelUiPresenter
    {
        void OnLocationSelection(SceneType locationId);
        void OnGraceSelection(GraceId graceId);
    }
}
