using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AugmentSaveEntry
{
    public string augmentId;
    public bool isUnlocked;
    public List<UpgradeSaveEntry> upgrades = new List<UpgradeSaveEntry>();
}
[System.Serializable]
public class UpgradeSaveEntry
{
    public StatKey statKey;
    public int level;

    public UpgradeSaveEntry() { }

    public UpgradeSaveEntry(StatKey statKey, int level)
    { 
        this.statKey = statKey; 
        this.level = level; 
    }

}