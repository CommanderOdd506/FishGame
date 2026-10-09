using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public enum StatKey { BoostSpeed, BoostDuration, RadarRange}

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
    public int statValue;
    public int cost;
}