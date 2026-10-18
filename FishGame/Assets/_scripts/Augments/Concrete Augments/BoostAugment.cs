using UnityEngine;
using UnityEngine.UI;

public class BoostAugment : AugmentBehaviour
{
    public GameObject boostButton;
    public BoatController boatController;

    [SerializeField] private float speed = 10;
    [SerializeField] private float duration = 1;
    [SerializeField] private float cooldown = 2;

    private float defaultSpeed;
    private float defaultDuration;
    private float defaultCooldown;

    public Image cooldownSlider;

    // CHANGED: timer counts up toward cooldownTotal instead of down to 0
    private float cooldownTimer = 0;
    private float cooldownTotal = 0;
    private bool isOnCooldown = false;
    private Button boostButtonComponent;

    private void Awake()
    {
        defaultSpeed = speed;
        defaultDuration = duration;
        defaultCooldown = cooldown;

        // CHANGED: cache the Button so we can toggle interactable
        boostButtonComponent = boostButton.GetComponent<Button>();
    }

    private void Start()
    {
        boostButton.SetActive(isUnlocked);
        EndCooldown(); // CHANGED: start with empty fill + interactable button
    }

    private void Update()
    {
        if (!isOnCooldown) return;

        // CHANGED: tick up and drive the fill from 1 -> 0
        cooldownTimer += Time.deltaTime;
        cooldownSlider.fillAmount = 1f - Mathf.Clamp01(cooldownTimer / cooldownTotal);

        if (cooldownTimer >= cooldownTotal)
        {
            EndCooldown();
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
        if (isOnCooldown)
        {
            Debug.Log("Boost is on cooldown for " + (cooldownTotal - cooldownTimer) + " seconds.");
            return;
        }

        StartCooldown(duration + cooldown);
        boatController.ActivateBoost(speed, duration);
    }

    // CHANGED: new helpers so start/end state lives in one place
    private void StartCooldown(float total)
    {
        cooldownTotal = Mathf.Max(total, 0.01f); // avoid divide by zero
        cooldownTimer = 0;
        isOnCooldown = true;
        cooldownSlider.fillAmount = 1f;
        boostButtonComponent.interactable = false;
    }

    private void EndCooldown()
    {
        isOnCooldown = false;
        cooldownTimer = 0;
        cooldownSlider.fillAmount = 0f;
        boostButtonComponent.interactable = true;
    }

    public override void ResetToDefaults()
    {
        base.ResetToDefaults();
        speed = defaultSpeed;
        duration = defaultDuration;
        cooldown = defaultCooldown;
        EndCooldown(); // CHANGED
        boostButton.SetActive(false);
    }

    public override void UnlockUpgrade(StatKey key, int level)
    {
        Upgrade upgrade = GetUpgradeFromKey(key);
        if (upgrade == null || level < 1 || level > upgrade.levelEntries.Length)
        {
            Debug.LogWarning("Invalid upgrade " + key + " at level " + level);
            return;
        }

        base.UnlockUpgrade(key, level);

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