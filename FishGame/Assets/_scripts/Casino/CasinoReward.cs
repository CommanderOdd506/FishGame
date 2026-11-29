using System;

// Shared by every casino game (plinko slots, wheel segments, ...)
public enum CasinoRewardType { Multiplier, Nothing, CasinoFish }

[Serializable]
public class CasinoReward
{
    public string label;   // just for your own reference in the Inspector / logs
    public CasinoRewardType rewardType = CasinoRewardType.Multiplier;

    // Only used when rewardType is Multiplier. 0.5 = half the fish price back, 2 = double.
    public float multiplier = 2f;
}