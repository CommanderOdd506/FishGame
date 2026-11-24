using System;
using System.Collections.Generic;
using UnityEngine;
public class InventoryGridView : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    FishInventory inventory;
    public FishData testFish;
    public Transform slotGridParent;
    public int maxInventorySize = 20;
    public GameObject inventorySlotPrefab;

    // Turn on for grids that should only show Star variant fish (casino picker)
    public bool starOnly = false;

    private InventorySlot selectedSlot;

    public event Action<InventorySlot> SlotSelected;


    List<InventorySlot> slots = new List<InventorySlot>();
    void Start()
    {
        Refresh();
    }

    // Safe to call any time, even before Start has run.
    // The casino picker calls this every time it opens.
    public void Refresh()
    {
        if (inventory == null)
        {
            inventory = FishingManager.instance.GetFishInventory();
            if (inventory == null)
            {
                Debug.LogWarning(name + ": no inventory found on FishingManager");
                return;
            }
            inventory.OnChanged += DisplayInventoryGrid;
            InitializeSlots();
        }

        DisplayInventoryGrid(inventory);
    }

    private void OnDestroy()
    {
        if (inventory != null)
            inventory.OnChanged -= DisplayInventoryGrid;

        foreach (InventorySlot slot in slots)
        {
            if (slot != null)
                slot.SlotSelected -= UpdateSelectedSlot;
        }
    }

    void InitializeSlots()
    {
        foreach (InventorySlot slot in slots)
        {
            slot.SlotSelected -= UpdateSelectedSlot;
            Destroy(slot.gameObject);
        }
        slots.Clear();
        for (int i = 0; i < inventory.inventoryCap; i++)
        {
            GameObject newSlot = Instantiate(inventorySlotPrefab, slotGridParent);
            InventorySlot inventorySlot = newSlot.GetComponent<InventorySlot>();
            slots.Add(inventorySlot);
            inventorySlot.SlotSelected += UpdateSelectedSlot;
        }
    }

    public void DisplayInventoryGrid(FishInventory inventory)
    {
        if (inventory == null) return;

        if (slots.Count != inventory.inventoryCap)
        {
            InitializeSlots();
        }

        if (starOnly)
        {
            DisplayStarFishOnly(inventory);
            return;
        }

        for (int i = 0; i < inventory.inventoryCap; i++)
        {
            if (i < inventory.inventoryCap)
            {
                Fish displayFish = inventory.GetFishByIndex(i);

                if (displayFish != null)
                {
                    slots[i].Draw(SlotState.Occupied, displayFish);
                }
                else
                {
                    slots[i].Draw(SlotState.Empty);
                }

            }
            else
            {
                slots[i].gameObject.SetActive(false);
            }
        }
    }

    // Packs Star fish into the first slots and hides the rest
    void DisplayStarFishOnly(FishInventory inventory)
    {
        int slotIndex = 0;
        for (int i = 0; i < inventory.inventoryCap; i++)
        {
            Fish fish = inventory.GetFishByIndex(i);
            if (fish != null && fish.variant == FishVariant.Star)
            {
                slots[slotIndex].gameObject.SetActive(true);
                slots[slotIndex].Draw(SlotState.Occupied, fish);
                slotIndex++;
            }
        }

        for (int i = slotIndex; i < slots.Count; i++)
        {
            slots[i].gameObject.SetActive(false);
        }

        Debug.Log(name + ": star fish drawn = " + slotIndex);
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
    // Update is called once per frame
    void Update()
    {

    }
}