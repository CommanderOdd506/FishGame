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
        if (isUnlocked)
        {
            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;
                if (cooldownTimer < 0)
                {
                    cooldownTimer = 0;
                }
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
        cooldownTimer = cooldown;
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
        switch (key)
        {
            case StatKey.BoostSpeed:
                speed = upgrade.levelEntries[level - 1].statValue;
                break;
            case StatKey.BoostDuration:
                duration = upgrade.levelEntries[level - 1].statValue;
                break;
            default:
                Debug.LogWarning(key.ToString() + " is not an available upgrade to " + data.name);
                break;
        }
    }
}
