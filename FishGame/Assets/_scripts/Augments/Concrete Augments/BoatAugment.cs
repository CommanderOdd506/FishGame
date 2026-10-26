using UnityEngine;

public class BoatAugment : AugmentBehaviour
{
    private FishInventory inventory;

    public GameObject[] boats;

    public GameObject[] dualEngines;
    public GameObject[] medEngines;
    public GameObject[] rocketEngines;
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
        SetEngine(-1);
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
            SetEngine(level);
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

    private void SetEngine(int index)
    {

        foreach (var boat in boats)
        {
            boat.SetActive(false);
        }

        if (index == -1) return;

        switch (index)
        {
            case -1:
                return;
            case 0:
                break;
        }
        boats[index].SetActive(true);
    }
}
