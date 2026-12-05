using UnityEngine;

public class InventoryAugment : AugmentBehaviour
{
    private FishInventory inventory;
    private FishInventory Inventory
    {
        get
        {
            if (inventory == null)
                inventory = FishingManager.instance.GetFishInventory();
            return inventory;
        }
    }

    public int startingUpgradeSize = 7;

    public override void Unlock()
    {
        isUnlocked = true;
        Debug.Log("Inventory Augment Unlocked");
        Inventory.SetMaxInventory(startingUpgradeSize);
    }

    public override void UnlockUpgrade(StatKey key, int level)
    {
        base.UnlockUpgrade(key, level);
        Upgrade upgrade = GetUpgradeFromKey(key);
        if (upgrade != null && key == StatKey.InventorySize)
        {
            Inventory.SetMaxInventory((int)upgrade.levelEntries[level - 1].statValue);
            Debug.Log($"Upgrade {key} unlocked at level {level}");
        }
        else
        {
            Debug.LogWarning($"Upgrade with key {key} not found.");
        }
    }
}