using System.Collections.Generic;
using UnityEngine;

public class AugmentManager : MonoBehaviour
{
    public static AugmentManager Instance;

    public AugmentBehaviour[] augmentBehaviours;
    public PlayerWallet playerWallet;

    private Dictionary<AugmentData, AugmentBehaviour> augmentBehavioursDict = new Dictionary<AugmentData, AugmentBehaviour>();
    private HashSet<AugmentData> unlockedAugments = new HashSet<AugmentData>();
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
            return true;
        }
        return false;
    }

    public bool TryUpgradeAugment(AugmentData augmentData, StatKey statKey)
    {
        if (!augmentBehavioursDict.ContainsKey(augmentData)) return false;
        if (!unlockedAugments.Contains(augmentData)) return false;
        
        foreach(var upgrade in augmentData.upgrades)
        {
            if (upgrade.key == statKey)
            {
                break;
            }
        }

        return false;
    }
}
