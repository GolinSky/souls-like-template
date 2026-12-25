using UnityEngine;

namespace SoulsLike.Gameplay.World
{
    public interface IItemAcquisitionHud
    {
        void ShowAcquisition(string itemName, Sprite icon, int quantity);
    }
}
