using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class InventoryInspectPanel : MonoBehaviour
{
    public InventoryGridView inventoryGridView;
    public Image inspectImage;
    public TextMeshProUGUI fishName;

    private InventorySlot selectedSlot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryGridView.SlotSelected += InspectInventorySlot;
        inspectImage.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void InspectInventorySlot(InventorySlot inventorySlot)
    {
        Fish fish = inventorySlot.fish;

        if (fish != null)
        {
            inspectImage.gameObject.SetActive(true);
            inspectImage.sprite = fish.data.image;
            fishName.text = fish.data.name;
            selectedSlot = inventorySlot;
        }
    }

    public void ReleaseFishButton()
    {
        if (selectedSlot == null || selectedSlot.fish == null) return;

        Fish fish = selectedSlot.fish;
        FishingManager.instance.inventory.RemoveFish(fish, 1);

        //if the fish count is 0, clear the selected slot and hide the inspect panel
        if (fish.count <= 0)
        {
            selectedSlot.fish = null;
            inspectImage.gameObject.SetActive(false);
            fishName.text = "";
            selectedSlot = null;
        }
    }
}
