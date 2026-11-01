using UnityEngine;

public class FishingRodAugment : AugmentBehaviour
{
    public FishingCooldown fishingCooldown;
    public SweetSpotHitQTE sweetSpotQTE;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        ResetToDefaults();
    }
    public override void Unlock()
    {
        isUnlocked = true;
        sweetSpotQTE.SetGoldenSweetSpotActive(true);
        Debug.Log("Inventory Augment Unlocked");
    }
    public override void ResetToDefaults()
    {
        base.ResetToDefaults();
        fishingCooldown.SetCooldown(2);
        sweetSpotQTE.SetGoldenWidth(40);
        sweetSpotQTE.SetGoldenSweetSpotActive(false);
    }
    public override void UnlockUpgrade(StatKey key, int level)
    {
        base.UnlockUpgrade(key, level);
        Upgrade upgrade = GetUpgradeFromKey(key);
        if (upgrade != null && key == StatKey.RodCooldown)
        {
            //Inventory.SetMaxInventory((int)upgrade.levelEntries[level - 1].statValue);
            fishingCooldown.SetCooldown((int)upgrade.levelEntries[level - 1].statValue);
            Debug.Log($"Upgrade {key} unlocked at level {level}");
        }
        else if (upgrade != null && key == StatKey.RodGoldenSize)
        {
            sweetSpotQTE.SetGoldenSweetSpotActive(true);
            sweetSpotQTE.SetGoldenWidth((int)upgrade.levelEntries[level - 1].statValue);
        }
        else
        {
            Debug.LogWarning($"Upgrade with key {key} not found.");
        }
    }
}
