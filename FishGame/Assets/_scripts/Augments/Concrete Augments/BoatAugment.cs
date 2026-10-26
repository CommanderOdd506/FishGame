using UnityEngine;

public class BoatAugment : AugmentBehaviour
{
    private FishInventory inventory;

    public GameObject[] boats;
    private FishInventory Inventory
    {
        get
        {
            if (inventory == null)
                inventory = FishingManager.instance.GetFishInventory();
            return inventory;
        }
    }

    private void Awake()
    {
        SetBoat(0);
    }

    public override void Unlock()
    {
        isUnlocked = true;
        Debug.Log("Boat Augment Unlocked");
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

        if (upgrade != null && key == StatKey.BoatHull)
        {
            SetBoat(level);
            Debug.Log($"Upgrade {key} unlocked at level {level}");
        }
        else
        {
            Debug.LogWarning($"Upgrade with key {key} not found.");
        }

        if (upgrade != null && key == StatKey.BoatEngine)
        {
            SetBoat(level);
            Debug.Log($"Upgrade {key} unlocked at level {level}");
        }
        else
        {
            Debug.LogWarning($"Upgrade with key {key} not found.");
        }
    }

    private void SetBoat(int index)
    {
        foreach (var boat in boats)
        {
            boat.SetActive(false);
        }

        boats[index].SetActive(true);
    }
}
