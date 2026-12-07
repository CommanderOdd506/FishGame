using System;
using System.Collections.Generic;
using UnityEngine;

public class AugmentManager : MonoBehaviour, ISaveable
{
    public static AugmentManager Instance;

    public AugmentBehaviour[] augmentBehaviours;
    public PlayerWallet playerWallet;

    private Dictionary<AugmentData, AugmentBehaviour> augmentBehavioursDict = new Dictionary<AugmentData, AugmentBehaviour>();
    private HashSet<AugmentData> unlockedAugments = new HashSet<AugmentData>();
    public Dictionary<(AugmentData augment, StatKey key), int> unlockedLevels = new();

    public event Action<AugmentData> OnAugmentUnlocked;
    public event Action<AugmentData, StatKey, int> OnUpgradeUnlocked;
    public event Action OnAugmentsReset;

    public int GetUnlockedLevel(AugmentData augmentData, StatKey statKey)
    {
        unlockedLevels.TryGetValue((augmentData, statKey), out int unlockedCount);
        return unlockedCount;
    }

    public bool IsAugmentUnlocked(AugmentData augmentData) => unlockedAugments.Contains(augmentData);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        InitializeDictionary();
    }

    void InitializeDictionary()
    {
        foreach (var augment in augmentBehaviours)
        {
            if (augmentBehavioursDict.ContainsKey(augment.data))
            {
                continue;
            }

            augmentBehavioursDict.Add(augment.data, augment);
        }
    }

    //id helper
    public bool TryUnlockAugment(string augmentId)
    {
        foreach (AugmentBehaviour augment in augmentBehaviours)
        {
            if (augmentId == augment.data.id)
            {
                return TryUnlockAugment(augment.data);
            }
        }
        return false;
    }

    public bool TryUnlockAugment(AugmentData augmentData)
    {
        if (!augmentBehavioursDict.ContainsKey(augmentData)) return false;
        if (unlockedAugments.Contains(augmentData)) return false;

        if (playerWallet.TrySpend(augmentData.cost))
        {
            AudioManager.instance.PlayOneShot(UnityEngine.Random.Range(18, 21));
            augmentBehavioursDict[augmentData].Unlock();
            unlockedAugments.Add(augmentData);
            OnAugmentUnlocked?.Invoke(augmentData);
            return true;
        }
        Debug.Log("Not enough currency to unlock augment: " + augmentData.name);
        return false;
    }

    public bool TryUpgradeAugment(AugmentData augmentData, StatKey statKey, int levelIndex)
    {
        if (!augmentBehavioursDict.ContainsKey(augmentData)) return false;
        if (!unlockedAugments.Contains(augmentData)) return false;

        foreach (var upgrade in augmentData.upgrades)
        {
            // Check if the upgrade key matches the provided statKey
            if (upgrade.key == statKey)
            {

                // Get the current level for this augment and statKey
                int currentLevel = unlockedLevels.TryGetValue((augmentData, statKey), out int level) ? level : 0;
                if (levelIndex != currentLevel)
                {
                    Debug.Log("Level " + levelIndex + " is not the next level for " + statKey);
                    return false;
                }

                AugmentBehaviour augmentBehaviour = augmentBehavioursDict[augmentData];
                if (augmentBehaviour != null)
                {
                    if (upgrade.levelEntries == null || currentLevel >= upgrade.levelEntries.Length)
                    {
                        Debug.Log("Upgrade already at max level: " + statKey);
                        return false;
                    }

                    int upgradeCost = upgrade.levelEntries[currentLevel].cost;

                    if (playerWallet.TrySpend(upgradeCost))
                    {
                        AudioManager.instance.PlayOneShot(UnityEngine.Random.Range(18, 21));
                        augmentBehaviour.UnlockUpgrade(statKey, currentLevel + 1);
                        unlockedLevels[(augmentData, statKey)] = currentLevel + 1;

                        OnUpgradeUnlocked?.Invoke(augmentData, statKey, currentLevel + 1);
                        return true;
                    }

                    return false;
                }
                break;
            }
        }
        Debug.Log("Upgrade not found for augment: " + augmentData.name + " with statKey: " + statKey);
        return false;
    }

    //Save stuff

    public void Save(SaveData saveData)
    {
        AugmentSaveEntry[] augmentEntries = new AugmentSaveEntry[augmentBehaviours.Length];
        int i = 0;
        foreach (AugmentBehaviour augmentBehaviour in augmentBehavioursDict.Values)
        {
            AugmentSaveEntry saveEntry = new AugmentSaveEntry();
            saveEntry.augmentId = augmentBehaviour.data.id;
            saveEntry.isUnlocked = augmentBehaviour.isUnlocked;

            //upgrades

            foreach (KeyValuePair<StatKey, int> pair in augmentBehaviour.upgrades)
            {
                UpgradeSaveEntry upgradeSaveEntry = new UpgradeSaveEntry(pair.Key, pair.Value);
                saveEntry.upgrades.Add(upgradeSaveEntry);
            }

            augmentEntries[i++] = saveEntry;
        }
        saveData.AugmentSaveEntries = augmentEntries;
    }

    void ResetAugments()
    {
        unlockedAugments.Clear();
        unlockedLevels.Clear();

        foreach (AugmentBehaviour augmentBehaviour in augmentBehavioursDict.Values)
        {
            augmentBehaviour.ResetToDefaults();
        }

        OnAugmentsReset?.Invoke();
    }

    public void Load(SaveData saveData)
    {
        ResetAugments();
        if (saveData.AugmentSaveEntries == null || saveData.AugmentSaveEntries.Length == 0)
        {
            Debug.Log("No save data for augments.");
            return;
        }

        foreach (AugmentSaveEntry augmentSaveEntry in saveData.AugmentSaveEntries)
        {
            // skip empty slots and augments that weren't unlocked when saved
            if (augmentSaveEntry == null || !augmentSaveEntry.isUnlocked) continue;

            AugmentBehaviour augmentBehaviour = FindAugmentById(augmentSaveEntry.augmentId);
            if (augmentBehaviour == null)
            {
                Debug.LogWarning("Saved augment not found: " + augmentSaveEntry.augmentId);
                continue;
            }

            AugmentData augmentData = augmentBehaviour.data;
            UnlockWithoutCost(augmentData);

            if (augmentSaveEntry.upgrades == null) continue;

            foreach (UpgradeSaveEntry upgradeSaveEntry in augmentSaveEntry.upgrades)
            {
                Upgrade upgrade = augmentBehaviour.GetUpgradeFromKey(upgradeSaveEntry.statKey);
                if (upgrade == null || upgrade.levelEntries == null || upgrade.levelEntries.Length == 0) continue;

                int savedLevel = Mathf.Clamp(upgradeSaveEntry.level, 0, upgrade.levelEntries.Length);
                if (savedLevel == 0) continue;

                augmentBehaviour.UnlockUpgrade(upgradeSaveEntry.statKey, savedLevel);
                unlockedLevels[(augmentData, upgradeSaveEntry.statKey)] = savedLevel;
                OnUpgradeUnlocked?.Invoke(augmentData, upgradeSaveEntry.statKey, savedLevel);
            }
        }
    }

    // unlocks without spending, used only when loading
    void UnlockWithoutCost(AugmentData augmentData)
    {
        if (unlockedAugments.Contains(augmentData)) return;

        augmentBehavioursDict[augmentData].Unlock();
        unlockedAugments.Add(augmentData);
        OnAugmentUnlocked?.Invoke(augmentData);
    }

    AugmentBehaviour FindAugmentById(string augmentId)
    {
        foreach (AugmentBehaviour augmentBehaviour in augmentBehaviours)
        {
            if (augmentBehaviour.data.id == augmentId)
                return augmentBehaviour;
        }
        return null;
    }

    public void DebugUnlockAllAugments()
    {
        foreach (AugmentData augmentData in augmentBehavioursDict.Keys)
        {
            UnlockWithoutCost(augmentData);
        }
    }
    public void DebugUnlockEverything()
    {
        DebugUnlockAllAugments();

        foreach (AugmentData augmentData in augmentBehavioursDict.Keys)
        {
            UnlockAllUpgradesFor(augmentData);
        }
    }

    // Sets every upgrade on this augment to its max level, skipping ones already maxed
    void UnlockAllUpgradesFor(AugmentData augmentData)
    {
        AugmentBehaviour augmentBehaviour = augmentBehavioursDict[augmentData];

        foreach (Upgrade upgrade in augmentData.upgrades)
        {
            if (upgrade.levelEntries == null) continue;

            int maxLevel = upgrade.levelEntries.Length;
            int currentLevel = GetUnlockedLevel(augmentData, upgrade.key);

            bool alreadyMaxed = currentLevel >= maxLevel;
            if (alreadyMaxed) continue;

            augmentBehaviour.UnlockUpgrade(upgrade.key, maxLevel);
            unlockedLevels[(augmentData, upgrade.key)] = maxLevel;
            OnUpgradeUnlocked?.Invoke(augmentData, upgrade.key, maxLevel);
        }
    }
}
