using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class InventoryInspectPanel : MonoBehaviour
{
    public InventoryGridView inventoryGridView;
    public Image inspectImage;
    public TextMeshProUGUI fishName;
    public GameObject inspectPanel;
    public Material starFoilMat;

    private InventorySlot selectedSlot;
    private StarFoilEffect inspectFoil;

    void Start()
    {
        inspectFoil = inspectImage.GetComponent<StarFoilEffect>();
        inventoryGridView.SlotSelected += InspectInventorySlot;
        inspectPanel.SetActive(false);
    }

    void InspectInventorySlot(InventorySlot inventorySlot)
    {
        Fish fish = inventorySlot.fish;

        if (fish != null)
        {
            inspectPanel.gameObject.SetActive(true);
            inspectImage.sprite = fish.data.image;

            bool isStar = fish.variant == FishVariant.Star;
            inspectImage.material = isStar ? starFoilMat : null;
            if (inspectFoil != null) inspectFoil.enabled = isStar;

            fishName.text = fish.data.name;
            selectedSlot = inventorySlot;
        }
    }

    public void ReleaseFishButton()
    {
        if (selectedSlot == null || selectedSlot.fish == null) return;

        Fish fish = selectedSlot.fish;
        FishingManager.instance.inventory.RemoveFish(fish, 1);

        HideInspectPanel();
    }

    private void HideInspectPanel()
    {
        selectedSlot.fish = null;
        inspectPanel.gameObject.SetActive(false);
        fishName.text = "";

        inspectImage.material = null;
        if (inspectFoil != null) inspectFoil.enabled = false;

        selectedSlot = null;
    }
}