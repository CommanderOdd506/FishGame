using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using static UnityEditor.UIElements.ToolbarMenu;
public class FishInventory : MonoBehaviour
{
    List<Fish> inventory = new List<Fish>();
    int inventoryCap = 5;
    public bool TryAddFish(FishData fishData, FishVariant variant, int amount = 1)
    {
        Fish fish = TryGetFish(fishData, variant, amount);
        if (fish != null && fish.count + amount <= fishData.stackAmount)
        {
            Debug.Log("Inventory Already contained " + fish.count + " " + fishData.name + ", " + amount + " have been added to make " + (fish.count + amount));
            fish.count += amount;
            return true;
        }
        else if(inventory.Count < inventoryCap && amount <= fishData.stackAmount)
        {
            Debug.Log("Inventory Did not contain " + fishData.name + ", " + amount + " have been added to make " + amount);
            Fish newFish = new Fish(fishData, variant, amount);
            inventory.Add(newFish);
            return true;
        }
        return false;
    }

    public Fish TryGetFish(FishData fishData, FishVariant variant, int amount)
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
}
