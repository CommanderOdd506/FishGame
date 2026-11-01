using System;
using System.Collections.Generic;
using UnityEngine;
public class FishInventory
{
    List<Fish> inventory = new List<Fish>();
    public int inventoryCap = 5;

    public event Action<FishInventory> OnChanged;
    public bool TryAddFish(FishData fishData, FishVariant variant, int amount = 1)
    {
        Fish fish = TryGetFish(fishData, variant, amount);
        if (fish != null && fish.count + amount <= fishData.stackAmount)
        {
            Debug.Log("Inventory Already contained " + fish.count + " " + fishData.name + ", " + amount + " have been added to make " + (fish.count + amount));
            fish.count += amount;
            OnChanged?.Invoke(this);
            return true;
        }
        else if (inventory.Count < inventoryCap && amount <= fishData.stackAmount)
        {
            Debug.Log("Inventory Did not contain " + fishData.name + ", " + amount + " have been added to make " + amount);
            Fish newFish = new Fish(fishData, variant, amount);
            inventory.Add(newFish);
            OnChanged?.Invoke(this);
            return true;
        }
        return false;
    }

    public Fish[] GetAllFish()
    {
        return inventory.ToArray();
    }

    public Fish TryGetFish(FishData fishData, FishVariant variant = FishVariant.Normal, int amount = 1)
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            bool sameFish = fishData == inventory[i].data && variant == inventory[i].variant;
            bool hasRoom = inventory[i].count + amount <= fishData.stackAmount;

            if (sameFish && hasRoom)
            {
                return inventory[i];
            }
        }
        return null;
    }

    public Fish GetFishByIndex(int index)
    {
        if (index > -1 && inventory.Count > index)
            return inventory[index];

        return null;
    }

    public void RemoveAllFish()
    {
        inventory.Clear();
        OnChanged?.Invoke(this);
    }

    public void RemoveFish(Fish fish, int amount = 1)
    {
        if (fish == null || amount <= 0) return;

        fish.count -= amount;
        if (fish.count <= 0)
        {
            fish.count = 0;
            inventory.Remove(fish);
        }
        OnChanged?.Invoke(this);
    }

    Fish FindFish(FishData fishData, FishVariant variant = FishVariant.Normal)
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i].data == fishData && inventory[i].variant == variant)
                return inventory[i];
        }
        return null;
    }

    public void RemoveFish(FishData fishData, int amount = 1, FishVariant variant = FishVariant.Normal)
    {
        RemoveFish(FindFish(fishData, variant), amount);
    }

    public void ExpandInventory(int amount = 1)
    {
        inventoryCap += amount;
        OnChanged?.Invoke(this);
    }

    public void SetMaxInventory(int amount)
    {
        inventoryCap = amount;
        OnChanged?.Invoke(this);
    }

    public void RestoreFromSave(List<Fish> savedFish, int savedCap)
    {
        inventoryCap = savedCap;
        inventory.Clear();
        inventory.AddRange(savedFish);
        OnChanged?.Invoke(this);
    }

    public bool ContainsFish(FishData fishData, FishVariant variant = FishVariant.Normal, int amount = 1)
    {
        int totalCount = 0;

        for (int i = 0; i < inventory.Count; i++)
        {
            bool sameFish = fishData == inventory[i].data && variant == inventory[i].variant;

            if (sameFish)
            {
                totalCount += inventory[i].count;

                if (totalCount >= amount)
                    return true;
            }
        }
        return false;
    }


}
