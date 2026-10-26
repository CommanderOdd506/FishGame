using System.Collections;
using TMPro;
using UnityEngine;

public class ReputationCounterUI : MonoBehaviour
{
    [Header("References")]
    public PlayerWallet wallet;
    public TextMeshProUGUI counterText;
    public TextMeshProUGUI gainText;

    [Header("Count-Up Animation")]
    public float baseCountSpeed = 10f;
    public float maxCountSpeed = 50f;
    [Tooltip("Longest a count animation can take (seconds). Large changes speed up to finish within this.")]
    public float maxCountDuration = 2f;

    [Header("Gain Notification")]
    public float gainFadeDuration = 1.5f;
    public Color positiveGainColor = Color.green;

    private float displayedReputation;
    private int targetReputation;
    private int lastReputationAmount;
    private float currentCountSpeed;
    private int animationStartAmount;
    private bool isInitializing = true;
    private float gainTimer;
    private Color notificationColor;

    private void Awake()
    {
        if (gainText != null)
        {
            notificationColor = positiveGainColor;
            SetGainAlpha(0f);
        }
    }

    private void OnEnable()
    {
        if (wallet == null)
        {
            Debug.LogError(
                "ReputationCounterUI: Wallet is not assigned.", this);
            return;
        }

        displayedReputation = wallet.ReputationAmount;
        targetReputation = wallet.ReputationAmount;
        lastReputationAmount = wallet.ReputationAmount;
        animationStartAmount = wallet.ReputationAmount;
        currentCountSpeed = 0f;
        isInitializing = true;

        if (counterText != null)
            counterText.text = targetReputation.ToString();

        if (gainText != null)
            SetGainAlpha(0f);

        wallet.ReputationChanged += UpdateCounter;

        StartCoroutine(FinishInitialization());
    }

    private void Update()
    {
        //Animate the displayed reputation toward the new total
        if (!Mathf.Approximately(displayedReputation, targetReputation))
        {
            displayedReputation = Mathf.MoveTowards(
                displayedReputation,
                targetReputation,
                currentCountSpeed * Time.deltaTime
            );

            if (counterText != null)
            {
                counterText.text =
                    Mathf.RoundToInt(displayedReputation).ToString();
            }
        }

        //Fade the reputation gain notification
        if (gainTimer > 0f)
        {
            gainTimer -= Time.deltaTime;

            float alpha = gainFadeDuration > 0f
                ? Mathf.Clamp01(gainTimer / gainFadeDuration)
                : 0f;

            SetGainAlpha(alpha);
        }
        else
        {
            SetGainAlpha(0f);
        }
    }

    private IEnumerator FinishInitialization()
    {
        //Allow the save system to restore the saved reputation
        yield return null;

        if (wallet != null)
        {
            displayedReputation = wallet.ReputationAmount;
            targetReputation = wallet.ReputationAmount;
            lastReputationAmount = wallet.ReputationAmount;
            animationStartAmount = wallet.ReputationAmount;

            if (counterText != null)
                counterText.text = targetReputation.ToString();
        }

        isInitializing = false;
    }


    private void UpdateCounter(int newTotal)
    {
        if (isInitializing)
        {
            displayedReputation = newTotal;
            targetReputation = newTotal;
            lastReputationAmount = newTotal;
            animationStartAmount = newTotal;

            if (counterText != null)
                counterText.text = newTotal.ToString();

            return;
        }

        //Reputation is only allowed to increase
        if (newTotal <= lastReputationAmount)
            return;

        //Check whether the previous counting animation is still running
        bool wasAnimating = !Mathf.Approximately(
            displayedReputation, targetReputation);

        //Begin a new sequence only if the previous animation has finished
        if (!wasAnimating)
            animationStartAmount = lastReputationAmount;

        lastReputationAmount = newTotal;
        targetReputation = newTotal;

        //Total reputation gained since this counting sequence began
        int totalGained = newTotal - animationStartAmount;

        //Adjust speed for the latest target
        float remainingDistance = Mathf.Abs(
            targetReputation - displayedReputation);

        float speedTier = Mathf.Ceil(remainingDistance / 10f);

        //Original tiered speed - keeps small changes feeling the same
        float tieredSpeed = remainingDistance > 0f
            ? Mathf.Min(speedTier * baseCountSpeed, maxCountSpeed)
            : 0f;

        //Speed needed to finish within maxCountDuration - takes over for big changes
        float durationCappedSpeed = maxCountDuration > 0f
            ? remainingDistance / maxCountDuration
            : 0f;

        currentCountSpeed = Mathf.Max(tieredSpeed, durationCappedSpeed);

        //Refresh the notification with the cumulative gain
        if (totalGained > 0)
            ShowGainNotification(totalGained);
    }


    private void ShowGainNotification(int amount)
    {
        if (gainText == null)
            return;

        gainText.text = $"+{amount}";
        notificationColor = positiveGainColor;
        gainText.color = notificationColor;

        gainTimer = Mathf.Max(0f, gainFadeDuration);
        SetGainAlpha(gainFadeDuration > 0f ? 1f : 0f);
    }

    private void SetGainAlpha(float alpha)
    {
        if (gainText == null)
            return;

        Color color = notificationColor;
        color.a = alpha;
        gainText.color = color;
    }

    private void OnDisable()
    {
        if (wallet != null)
            wallet.ReputationChanged -= UpdateCounter;
    }
}