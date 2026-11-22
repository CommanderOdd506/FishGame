using UnityEngine;

// Put this on the select-fish popup root (a child of the casino panel).
// Its InventoryGridView should have starOnly turned on.
public class CasinoFishSelectPanel : MonoBehaviour
{
    public CasinoUI casinoUI;
    public InventoryGridView inventoryGridView;
    public GameObject panel;

    private bool isSubscribed;

    public void Show()
    {
        panel.SetActive(true);

        // Subscribe here instead of Start, so it works even if the popup starts inactive.
        if (!isSubscribed)
        {
            inventoryGridView.SlotSelected += OnSlotSelected;
            isSubscribed = true;
        }

        // Draw now instead of waiting on the grid's Start
        inventoryGridView.Refresh();
    }

    public void Hide()
    {
        panel.SetActive(false);
    }

    void OnDestroy()
    {
        if (isSubscribed && inventoryGridView != null)
            inventoryGridView.SlotSelected -= OnSlotSelected;
    }

    void OnSlotSelected(InventorySlot inventorySlot)
    {
        if (inventorySlot == null || inventorySlot.fish == null) return;

        // CasinoUI hides this popup.
        casinoUI.SelectFish(inventorySlot.fish);
    }

    // Hook up to a close/X button on the popup.
    public void CloseButton()
    {
        casinoUI.CancelSelectFish();
    }
}