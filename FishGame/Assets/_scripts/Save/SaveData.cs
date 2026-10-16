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
}

[System.Serializable]
public class FishSaveEntry
{
    public string fishId;
    public FishVariant variant;
    public int count;
}