using UnityEngine;

public class BoostAugment : AugmentBehaviour
{
    public GameObject boostButton;
    public BoatController boatController;

    [SerializeField] private float speed = 10;
    [SerializeField] private float duration = 1;
    [SerializeField] private float cooldown = 2;

    float cooldownTimer = 0;
    private void Start()
    {
        boostButton.SetActive(false);
    }

    private void Update()
    {
        // CHANGED: always tick the timer, so it can't get stuck if isUnlocked is set some other way
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer < 0)
            {
                cooldownTimer = 0;
            }
        }
    }

    public override void Unlock()
    {
        isUnlocked = true;
        Debug.Log("Boost Unlocked");
        boostButton.SetActive(true);
    }

    public void BoostButton()
    {
        if (cooldownTimer > 0)
        {
            Debug.Log("Boost is on cooldown for " + cooldownTimer + " seconds.");
            return;
        }
        // CHANGED: cooldown now starts after the boost ends, not when it starts
        cooldownTimer = duration + cooldown;
        boatController.ActivateBoost(speed, duration);
    }

    Upgrade GetUpgradeFromKey(StatKey key)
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

    public override void UnlockUpgrade(StatKey key, int level)
    {
        Upgrade upgrade = GetUpgradeFromKey(key);
        // CHANGED: guard against a missing upgrade or a bad level number
        if (upgrade == null || level < 1 || level > upgrade.levelEntries.Length)
        {
            Debug.LogWarning("Invalid upgrade " + key + " at level " + level);
            return;
        }

        switch (key)
        {
            case StatKey.BoostSpeed:
                speed = upgrade.levelEntries[level - 1].statValue;
                break;
            case StatKey.BoostDuration:
                duration = upgrade.levelEntries[level - 1].statValue;
                break;
            case StatKey.BoostCooldown:
                cooldown = upgrade.levelEntries[level - 1].statValue;
                break;
            default:
                Debug.LogWarning(key.ToString() + " is not an available upgrade to " + data.name);
                break;
        }
    }
}