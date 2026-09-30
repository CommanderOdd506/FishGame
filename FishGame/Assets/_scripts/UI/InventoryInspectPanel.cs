using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class InventoryInspectPanel : MonoBehaviour
{

    public InventoryGridView inventoryGridView;
    public Image inspectImage;
    public TextMeshProUGUI fishName;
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
        }
    }
}
