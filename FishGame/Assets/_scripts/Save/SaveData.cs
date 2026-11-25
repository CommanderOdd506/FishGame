[System.Serializable]
public class SaveData
{
    public int coins;
    public string name;
    public float playTime;
    public int reputation;
    public AugmentSaveEntry[] AugmentSaveEntries;
    public FishSaveEntry[] fishSaveEntries;
    public int fishInventoryCap;
    public int licenseId;
    public QuestSaveEntry quest1;
    public QuestSaveEntry quest2;
    public string[] caughtFishIds;
    public int lastDock = 0;
    public bool tutorialComplete;
    public MilestoneCounterSave[] milestoneCounters;
    public string[] completedMilestones;
}

[System.Serializable]
public class FishSaveEntry
{
    public string fishId;
    public FishVariant variant;
    public int count;
}
[System.Serializable]
public class QuestSaveEntry
{
    public string[] fishIds;
    public int reputationReward;
    public int coinReward;
}