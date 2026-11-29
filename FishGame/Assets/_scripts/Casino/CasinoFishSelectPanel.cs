using UnityEngine;
using UnityEngine.Serialization;

// Put this on the select-fish popup root (a child of the casino panel).
// Its InventoryGridView should have starOnly turned on.
// Works with any casino game (PlinkoUI, WheelUI). Each game needs its own picker.
public class CasinoFishSelectPanel : MonoBehaviour
{
    [FormerlySerializedAs("casinoUI")]
    public CasinoGameUI casinoGame;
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

        // The casino game hides this popup.
        casinoGame.SelectFish(inventorySlot.fish);
    }

    // Hook up to a close/X button on the popup.
    public void CloseButton()
    {
        casinoGame.CancelSelectFish();
    }
}