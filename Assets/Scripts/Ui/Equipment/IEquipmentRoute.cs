using System;
using SoulsLike.Gameplay.Equipment;
using SoulsLike.Ui.PauseNavigation;

namespace SoulsLike.Ui.Equipment
{
    public interface IEquipmentRoute : IPauseNavigationRoute
    {
        event Action<EquipmentSlotId> InventoryRequested;

        void SelectItem(InventoryEntryId entryId);
    }
}
