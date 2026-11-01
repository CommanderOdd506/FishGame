using UnityEngine;
using UnityEngine.UI;
public class FishingCooldown : MonoBehaviour
{
    public GameObject fishingButton;
    public Image cooldownSlider;
    [SerializeField] private float cooldown = 2;
    private float defaultCooldown;

    private float cooldownTimer = 0;
    private float cooldownTotal = 0;
    private bool isOnCooldown = false;
    private Button fishButtonComponent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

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

    void Start()
    {
        defaultCooldown = cooldown;
        fishButtonComponent = fishingButton.GetComponent<Button>();
        FishingManager.instance.FishingStopped += OnFishingStopped;
    }

    private void OnDestroy()
    {
        if (FishingManager.instance != null)
            FishingManager.instance.FishingStopped -= OnFishingStopped;
    }

    private void OnFishingStopped()
    {
        // restarts even if a cooldown is already running
        cooldownTotal = Mathf.Max(cooldown, 0.01f);
        cooldownTimer = 0;
        isOnCooldown = true;
        cooldownSlider.fillAmount = 1f;
        fishButtonComponent.interactable = false;
    }

    public void SetCooldown(float newCooldown)
    {
        cooldown = Mathf.Max(newCooldown, 0f);
    }

    public void ResetCooldownToDefault()
    {
        cooldown = defaultCooldown;
    }
    private void EndCooldown()
    {
        isOnCooldown = false;
        cooldownTimer = 0;
        cooldownSlider.fillAmount = 0f;
        fishButtonComponent.interactable = true;
    }

}
