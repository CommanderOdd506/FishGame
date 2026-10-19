using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopInspectPanel : MonoBehaviour
{
    public PlayerWallet playerWallet;
    public InventoryGridView inventoryGridView;
    public Image inspectImage;
    public TextMeshProUGUI fishName;
    public TextMeshProUGUI fishPrice;
    public GameObject inspectPanelElements;

    private InventorySlot selectedSlot;

    void Start()
    {
        inventoryGridView.SlotSelected += InspectInventorySlot;
        HidePanel();
    }

    void OnDestroy()
    {
        if (inventoryGridView != null)
            inventoryGridView.SlotSelected -= InspectInventorySlot;
    }

    void InspectInventorySlot(InventorySlot inventorySlot)
    {
        if (inventorySlot == null || inventorySlot.fish == null)
        {
            HidePanel();
            return;
        }

        selectedSlot = inventorySlot;
        inspectImage.sprite = inventorySlot.fish.data.image;
        fishName.text = inventorySlot.fish.data.name;
        fishPrice.text = inventorySlot.fish.data.price.ToString();
        inspectPanelElements.SetActive(true);
    }

    public void SellFishButton()
    {
        if (selectedSlot == null || selectedSlot.fish == null) return;

        Fish fish = selectedSlot.fish;
        int price = fish.data.price;

        FishingManager.instance.inventory.RemoveFish(fish, 1);
        playerWallet.TryAdd(price);

        if (fish.count <= 0)
            HidePanel();
    }

    void HidePanel()
    {
        inspectPanelElements.SetActive(false);
        selectedSlot = null;
    }
}