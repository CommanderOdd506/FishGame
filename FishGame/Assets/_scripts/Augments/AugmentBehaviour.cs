using System.Collections.Generic;
using UnityEngine;

public class AugmentBehaviour : MonoBehaviour
{
    public AugmentData data;
    public bool isUnlocked;

    public Dictionary<StatKey, int> upgrades = new Dictionary<StatKey, int>();

    public virtual void Unlock() { }

    public Upgrade GetUpgradeFromKey(StatKey key)
    {
        foreach (var upgrade in data.upgrades)
        {
            if (upgrade.key == key)
            {
                return upgrade;
            }
        }
        return null;
    }

    public virtual void ResetToDefaults()
    {
        isUnlocked = false;
        upgrades.Clear();
    }
    
    public virtual void UnlockUpgrade(StatKey key, int level)
    {
        if (upgrades.ContainsKey(key))
        {
            upgrades[key] = level;
        }
        else
        {
            upgrades.Add(key, level);
        }
    }

}
