using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class InventoryInspectPanel : MonoBehaviour
{
    public InventoryGridView inventoryGridView;
    public Image inspectImage;
    public TextMeshProUGUI fishName;
    public TextMeshProUGUI fishCost;
    public GameObject inspectPanel;
    public Material starFoilMat;
    public GameObject starIcon;

    private InventorySlot selectedSlot;
    private StarFoilEffect inspectFoil;

    void Start()
    {
        inspectFoil = inspectImage.GetComponent<StarFoilEffect>();
        inventoryGridView.SlotSelected += InspectInventorySlot;
        inspectPanel.SetActive(false);
        SetStarEffect(false);
    }

    void InspectInventorySlot(InventorySlot inventorySlot)
    {
        Fish fish = inventorySlot.fish;

        if (fish != null)
        {
            inspectPanel.gameObject.SetActive(true);
            inspectImage.sprite = fish.data.image;
            SetStarEffect(fish.variant == FishVariant.Star);
            fishCost.text = fish.Price.ToString();
            fishName.text = fish.data.name;
            selectedSlot = inventorySlot;
        }
    }

    public void ReleaseFishButton()
    {
        if (selectedSlot == null || selectedSlot.fish == null) return;

        Fish fish = selectedSlot.fish;
        FishingManager.instance.inventory.RemoveFish(fish, 1);

        RefreshSelectedSlot();
    }

    // RemoveFish fires OnChanged, which redraws the grid and updates selectedSlot.fish.
    // If the slot still holds a fish (same stack, or whatever shifted into it), re-inspect it.
    private void RefreshSelectedSlot()
    {
        if (selectedSlot != null && selectedSlot.fish != null)
            InspectInventorySlot(selectedSlot);
        else
            HideInspectPanel();
    }

    private void HideInspectPanel()
    {
        inspectPanel.gameObject.SetActive(false);
        fishName.text = "";
        fishCost.text = "";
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