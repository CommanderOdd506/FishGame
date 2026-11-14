using UnityEngine;

public class BoatAugment : AugmentBehaviour
{
    private FishInventory inventory;

    public GameObject[] boats;

    public GameObject[] dualEngines;
    public GameObject[] medEngines;
    public GameObject[] rocketEngines;

    [Header("Engine Sounds")]
    public BoatEngineAudio boatEngineAudio;
    public EngineSoundProfile dualEngineSound;   // small prop
    public EngineSoundProfile medEngineSound;    // big prop
    public EngineSoundProfile rocketEngineSound; // jet

    public int CurrentBoatIndex { get; private set; }
    public GameObject CurrentBoat => boats[CurrentBoatIndex];

    public BoatController boatController;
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
        ResetToDefaults();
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
            boatController.SetStandardMoveSpeed(upgrade.levelEntries[level - 1].statValue);
            Debug.Log(upgrade.levelEntries[level - 1].statValue);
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
        CurrentBoatIndex = index;
    }

    private void SetEngine(int index)
    {
        index -= 1;
        foreach (var engine in dualEngines)
        {
            engine.SetActive(false);
        }
        foreach (var engine in medEngines)
        {
            engine.SetActive(false);
        }
        foreach (var engine in rocketEngines)
        {
            engine.SetActive(false);
        }

        // no engine = no sound, unless a case below picks one
        EngineSoundProfile engineSound = null;

        switch (index)
        {
            case 0:
                foreach (var engine in dualEngines)
                {
                    engine.SetActive(true);
                }
                engineSound = dualEngineSound;
                break;
            case 1:
                foreach (var engine in medEngines)
                {
                    engine.SetActive(true);
                }
                engineSound = medEngineSound;
                break;
            case 2:
                foreach (var engine in rocketEngines)
                {
                    engine.SetActive(true);
                }
                engineSound = rocketEngineSound;
                break;
        }

        if (boatEngineAudio != null)
        {
            boatEngineAudio.SetEngineProfile(engineSound);
        }
    }

    public override void ResetToDefaults()
    {
        base.ResetToDefaults();
        SetBoat(0);
        SetEngine(-1);
        boatController.SetStandardMoveSpeed(boatController.StartMoveSpeed);
    }
}