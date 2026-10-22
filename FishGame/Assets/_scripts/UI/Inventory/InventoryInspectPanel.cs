using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class InventoryInspectPanel : MonoBehaviour
{
    public InventoryGridView inventoryGridView;
    public Image inspectImage;
    public TextMeshProUGUI fishName;
    public GameObject inspectPanel;

    private InventorySlot selectedSlot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryGridView.SlotSelected += InspectInventorySlot;
        inspectPanel.SetActive(false);
    }

    // Update is called once per frame
    void InspectInventorySlot(InventorySlot inventorySlot)
    {
        Fish fish = inventorySlot.fish;

        if (fish != null)
        {
            inspectPanel.gameObject.SetActive(true);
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

        HideInspectPanel();
    }

    private void HideInspectPanel()
    {
        selectedSlot.fish = null;
        inspectPanel.gameObject.SetActive(false);
        fishName.text = "";
        selectedSlot = null;
    }
}
