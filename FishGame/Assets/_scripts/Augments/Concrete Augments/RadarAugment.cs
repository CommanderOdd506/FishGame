using UnityEngine;
using UnityEngine.UI;

public class RadarAugment : AugmentBehaviour
{
    public GameObject radarButton;
    public SphereCollider sphereCollider;
    public Renderer pulseVisual;

    [SerializeField] private float range = 30;
    [SerializeField] private float duration = 5;
    [SerializeField] private float cooldown = 10;
    [SerializeField] private float pulseLength = 1f; // seconds for the ping to grow from 0 to full range
    [SerializeField] private float visualSizeMultiplier = 1.1f;
    private float defaultRange;
    private float defaultDuration;
    private float defaultCooldown;

    public Image cooldownSlider;

    private float cooldownTimer = 0;
    private float cooldownTotal = 0;
    private bool isOnCooldown = false;
    private float pulseTimer = 0;
    private bool isPulsing = false;
    private Button radarButtonComponent;

    private void Awake()
    {
        defaultRange = range;
        defaultDuration = duration;
        defaultCooldown = cooldown;

        pulseVisual.gameObject.SetActive(false);

        radarButtonComponent = radarButton.GetComponent<Button>();
        sphereCollider.radius = 0f;
        sphereCollider.enabled = false;
    }

    private void Start()
    {
        radarButton.SetActive(isUnlocked);
        EndCooldown();
    }

    private void Update()
    {
        // Grow the sphere from 0 to full range, then turn it off
        if (isPulsing)
        {
            pulseTimer += Time.deltaTime;
            float pulseProgress = pulseTimer / pulseLength;

            sphereCollider.radius = Mathf.Lerp(0f, range, pulseProgress);

            // Quad is 1 unit wide, so scale it to the sphere's diameter
            float visualSize = sphereCollider.radius * 2f * visualSizeMultiplier;
            pulseVisual.transform.localScale = new Vector3(visualSize, visualSize, 1f);

            // Fade out as it grows
            Color pulseColor = pulseVisual.material.color;
            pulseColor.a = 1f - pulseProgress;
            pulseVisual.material.color = pulseColor;

            if (pulseTimer >= pulseLength)
            {
                isPulsing = false;
                sphereCollider.enabled = false;
                sphereCollider.radius = 0f;
                pulseVisual.gameObject.SetActive(false);
            }
        }

        if (!isOnCooldown) return;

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
        Debug.Log("Radar Unlocked");
        radarButton.SetActive(true);
    }

    public void RadarButton()
    {
        if (isOnCooldown)
        {
            Debug.Log("Radar is on cooldown for " + (cooldownTotal - cooldownTimer) + " seconds.");
            return;
        }

        StartCooldown(duration + cooldown);
        StartPulse();
    }

    private void StartPulse()
    {
        pulseTimer = 0;
        sphereCollider.radius = 0f;
        sphereCollider.enabled = true;
        isPulsing = true;
        pulseVisual.gameObject.SetActive(true);
        AudioManager.instance.PlayOneShot(5);
    }

    // Called by RadarPulseTrigger when the growing sphere touches something
    public void HandlePulseHit(Collider other)
    {
        FishingHotspot hotspot = other.GetComponentInParent<FishingHotspot>();

        if (hotspot != null)
        {
            hotspot.ShowTimer(duration);
        }
    }

    private void StartCooldown(float total)
    {
        cooldownTotal = Mathf.Max(total, 0.01f); // avoid divide by zero
        cooldownTimer = 0;
        isOnCooldown = true;
        cooldownSlider.fillAmount = 1f;
        radarButtonComponent.interactable = false;
    }

    private void EndCooldown()
    {
        isOnCooldown = false;
        cooldownTimer = 0;
        cooldownSlider.fillAmount = 0f;
        radarButtonComponent.interactable = true;
    }

    public override void ResetToDefaults()
    {
        base.ResetToDefaults();
        range = defaultRange;
        duration = defaultDuration;
        cooldown = defaultCooldown;
        EndCooldown();
        isPulsing = false;
        sphereCollider.radius = 0f;
        sphereCollider.enabled = false;
        radarButton.SetActive(false);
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
            case StatKey.RadarRange:
                range = upgrade.levelEntries[level - 1].statValue;
                break;
            case StatKey.RadarDuration:
                duration = upgrade.levelEntries[level - 1].statValue;
                break;
            case StatKey.RadarCooldown:
                cooldown = upgrade.levelEntries[level - 1].statValue;
                break;
            default:
                Debug.LogWarning(key.ToString() + " is not an available upgrade to " + data.name);
                break;
        }
    }
}