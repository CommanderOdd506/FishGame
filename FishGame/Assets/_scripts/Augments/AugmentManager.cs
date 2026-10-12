using System;
using System.Collections.Generic;
using UnityEngine;

public class AugmentManager : MonoBehaviour
{
    public static AugmentManager Instance;

    public AugmentBehaviour[] augmentBehaviours;
    public PlayerWallet playerWallet;

    private Dictionary<AugmentData, AugmentBehaviour> augmentBehavioursDict = new Dictionary<AugmentData, AugmentBehaviour>();
    private HashSet<AugmentData> unlockedAugments = new HashSet<AugmentData>();
    public Dictionary<(AugmentData augment, StatKey key), int> unlockedLevels = new();

    public event Action<AugmentData> OnAugmentUnlocked;
    public event Action<AugmentData, StatKey, int> OnUpgradeUnlocked;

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
    public bool TryUnlockAugment(AugmentData augmentData)
    {
        if (!augmentBehavioursDict.ContainsKey(augmentData)) return false;
        if (unlockedAugments.Contains(augmentData)) return false;

        if (playerWallet.TrySpend(augmentData.cost))
        {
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
}
