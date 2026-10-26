using System;

public enum StatKey { BoostSpeed, BoostDuration, BoostCooldown, RadarRange, InventorySize, BoatEngine, BoatHull }

[Serializable]
public class Upgrade
{
    public StatKey key;
    public string statName;
    public string description;
    public LevelEntry[] levelEntries;
}

[Serializable]
public struct LevelEntry
{
    public float statValue;
    public int cost;
}