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

    private InventorySlot selectedSlot;

    public event Action<InventorySlot> SlotSelected;


    List<InventorySlot> slots = new List<InventorySlot>();
    void Start()
    {
        inventory = FishingManager.instance.GetFishInventory();
        inventory.OnChanged += DisplayInventoryGrid;

        InitializeSlots();
        DisplayInventoryGrid(inventory);
    }

    private void OnDestroy()
    {
        inventory.OnChanged -= DisplayInventoryGrid;

        foreach (InventorySlot slot in slots)
        {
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
