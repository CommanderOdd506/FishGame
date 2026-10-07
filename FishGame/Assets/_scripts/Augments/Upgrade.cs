using System;
using UnityEngine;

public enum StatKey { BoostSpeed, RadarRange}

[Serializable]
public class Upgrade
{
    public StatKey key;
}
