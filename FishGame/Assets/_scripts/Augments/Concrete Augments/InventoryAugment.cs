using UnityEngine;

public class InventoryAugment : AugmentBehaviour
{
    private FishInventory inventory;
    public int startingUpgradeSize = 8;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventory = FishingManager.instance.GetFishInventory();
    }

    // Update is called once per frame
    public override void Unlock()
    {
        isUnlocked = true;
        Debug.Log("Boost Unlocked");
        inventory.SetMaxInventory(startingUpgradeSize);
    }

    public override void UnlockUpgrade(StatKey key, int level)
    {
        Upgrade upgrade = GetUpgradeFromKey(key);
        if (upgrade != null && key == StatKey.InventorySize)
        {
            inventory.SetMaxInventory((int)upgrade.levelEntries[level - 1].statValue);
            Debug.Log($"Upgrade {key} unlocked at level {level}");
        }
        else
        {
            Debug.LogWarning($"Upgrade with key {key} not found.");
        }
    }
}
