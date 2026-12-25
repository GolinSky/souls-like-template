using System;
using System.Collections.Generic;
using SoulsLike.Gameplay.Equipment;
using SoulsLike.Ui.PauseNavigation;

namespace SoulsLike.Ui.Inventory
{
    public interface IInventoryRoute : IPauseNavigationRoute
    {
        void Open(
            IReadOnlyCollection<ItemType> itemTypes,
            Action<InventoryEntryId> itemSelected);
    }
}
