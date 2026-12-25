using UnityEngine;

namespace SoulsLike.Gameplay.Entities
{
    public interface IItemAcquisitionHud
    {
        void ShowAcquisition(string itemName, Sprite icon, int quantity);
    }
}
