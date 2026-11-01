using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BeastiaryInspectPanel : MonoBehaviour
{
    public BeastiaryUI beastiaryUI;
    public Image inspectImage;
    public TextMeshProUGUI fishName;
    public TextMeshProUGUI fishPrice;
    public TextMeshProUGUI fishZone;
    public TextMeshProUGUI fishDescription;
    public GameObject inspectPanel;

    void Start()
    {
        beastiaryUI.SlotSelected += InspectBeastiarySlot;
        inspectPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        beastiaryUI.SlotSelected -= InspectBeastiarySlot;
    }

    void InspectBeastiarySlot(InventorySlot beastiarySlot)
    {
        Fish fish = beastiarySlot.fish;
        if (fish == null) return;

        inspectPanel.SetActive(true);

        bool fishCaughtBefore = BeastiaryManager.instance.caughtFish.Contains(fish.data);

        if (fishCaughtBefore)
        {
            inspectImage.sprite = fish.data.image;
            inspectImage.gameObject.SetActive(true);
            fishName.text = fish.data.name;
            fishPrice.text = fish.data.price.ToString();
            fishZone.text = "Tier " + fish.data.tier;
            fishDescription.text = "\"" + fish.data.description + "\"";
        }
        else
        {
            inspectImage.gameObject.SetActive(false);
            fishName.text = "???";
            fishPrice.text = "???";
            fishZone.text = "Tier " + fish.data.tier; // hint where to find it
            fishDescription.text = "Not yet discovered.";
        }
    }
}