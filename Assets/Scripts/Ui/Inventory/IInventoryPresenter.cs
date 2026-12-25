using SoulsLike.Gameplay.Equipment;

namespace SoulsLike.Ui.Inventory
{
    public interface IInventoryPresenter
    {
        void SelectPrimaryCategory(InventoryPrimaryCategory category);
        void SelectSubCategory(InventorySubCategory subCategory);
        void OnItemFocused(InventoryEntryId entryId);
        void OnItemSubmitted(InventoryEntryId entryId);
        void CloseInventory();
        void ToggleLoreView();
        void ToggleSimpleView();
    }
}
