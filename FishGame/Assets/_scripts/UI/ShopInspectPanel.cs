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
    public Material starFoilMat;
    public GameObject starIcon;

    private InventorySlot selectedSlot;
    private StarFoilEffect inspectFoil;

    void Start()
    {
        inspectFoil = inspectImage.GetComponent<StarFoilEffect>();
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

        SetStarEffect(inventorySlot.fish.variant == FishVariant.Star);

        fishName.text = inventorySlot.fish.data.name;
        fishPrice.text = inventorySlot.fish.Price.ToString();
        inspectPanelElements.SetActive(true);
    }

    public void SellFishButton()
    {
        if (selectedSlot == null || selectedSlot.fish == null) return;

        Fish fish = selectedSlot.fish;
        int price = fish.Price;

        FishingManager.instance.inventory.RemoveFish(fish, 1);
        playerWallet.TryAdd(price);

        RefreshSelectedSlot();
    }

    // RemoveFish fires OnChanged, which redraws the grid and updates selectedSlot.fish.
    // If the slot still holds a fish (same stack, or whatever shifted into it), re-inspect it.
    void RefreshSelectedSlot()
    {
        if (selectedSlot != null && selectedSlot.fish != null)
            InspectInventorySlot(selectedSlot);
        else
            HidePanel();
    }

    // CHANGED: public so ShopManager can clear it after Sell All
    public void HidePanel()
    {
        inspectPanelElements.SetActive(false);
        SetStarEffect(false);
        selectedSlot = null;
    }

    void SetStarEffect(bool isStar)
    {
        inspectImage.material = isStar ? starFoilMat : null;
        if (inspectFoil != null) inspectFoil.enabled = isStar;
        if (starIcon != null) starIcon.SetActive(isStar);
    }
}