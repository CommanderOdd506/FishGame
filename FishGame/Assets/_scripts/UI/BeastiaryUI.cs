using System;
using System.Collections.Generic;
using UnityEngine;

public class BeastiaryUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID = ScreenID.Beastiary;
    public ScreenID ScreenID => screenID;
    private FishData[] allFishData;
    public GameObject inventorySlotPrefab;
    public Transform slotGridParent;

    private InventorySlot selectedSlot;

    public event Action<InventorySlot> SlotSelected;

    List<InventorySlot> slots = new List<InventorySlot>();
    [SerializeField] private GameObject beastiaryPanel;

    private void Start()
    {
        this.allFishData = FishingManager.instance.allFishData;
        BeastiaryManager.instance.NewFishCaught += UpdateView;
        BeastiaryManager.instance.BeastiaryLoaded += InitializeSlots;
        InitializeSlots();
    }

    private void OnDestroy()
    {
        BeastiaryManager.instance.NewFishCaught -= UpdateView;
        BeastiaryManager.instance.BeastiaryLoaded -= InitializeSlots;
    }
    void InitializeSlots()
    {
        foreach (InventorySlot slot in slots)
        {
            slot.SlotSelected -= UpdateSelectedSlot;
            Destroy(slot.gameObject);
        }
        slots.Clear();
        for (int i = 0; i < allFishData.Length; i++)
        {
            GameObject newSlot = Instantiate(inventorySlotPrefab, slotGridParent);
            InventorySlot inventorySlot = newSlot.GetComponent<InventorySlot>();
            slots.Add(inventorySlot);
            inventorySlot.SlotSelected += UpdateSelectedSlot;

            bool fishCaughtBefore = BeastiaryManager.instance.caughtFish.Contains(allFishData[i]);
            slots[i].Draw(SlotState.Occupied, new Fish(allFishData[i], FishVariant.Normal, 1), false, fishCaughtBefore);
        }
    }

    private void UpdateSelectedSlot(InventorySlot slot)
    {

        if (slot == null) return;

        selectedSlot = slot;
        if (slot.fish != null)
        {
            SlotSelected?.Invoke(slot);
            Debug.Log(slot.fish.data.name);
        }
    }
    public void UpdateView(FishData data)
    {
        int index = 0;

        for (; index < allFishData.Length; index++)
        {
            if (allFishData[index] == data)
            {
                break;
            }
        }
        if (index >= allFishData.Length) return;

        slots[index].Draw(SlotState.Occupied, new Fish(allFishData[index], FishVariant.Normal, 1), false, true);

    }

    public void OnShow()
    {
        Debug.Log("DockUI.OnShow called");

        if (beastiaryPanel != null)
            beastiaryPanel.SetActive(true);
        else
            Debug.LogWarning("DockUI: Dock Panel is not assigned");
    }

    public void OnHide()
    {
        if (beastiaryPanel != null)
            beastiaryPanel.SetActive(false);
    }
}
