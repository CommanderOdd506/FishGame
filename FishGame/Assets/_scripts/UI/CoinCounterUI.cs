using TMPro;
using UnityEngine;

public class CoinCounterUI : MonoBehaviour
{
    [Header("References")]
    public PlayerWallet wallet;
    public TextMeshProUGUI counterText;
    public TextMeshProUGUI gainText;

    [Header("Count-Up / Count-Down Animation")]
    public float baseCountSpeed = 10f;
    public float maxCountSpeed = 50f;
    [Tooltip("Longest a count animation can take (seconds). Large changes speed up to finish within this.")]
    public float maxCountDuration = 2f;

    [Header("Gain / Spend Notification")]
    public float gainFadeDuration = 1.5f;
    public Color positiveGainColor = Color.green;
    public Color negativeGainColor = Color.red;

    private float displayedCoins;
    private int targetCoins;
    private int lastWalletAmount;
    private float currentCountSpeed;
    private bool isInitializing = true;
    private float gainTimer;
    private Color notificationColor;
    private int animationStartAmount;

    private void Awake()
    {
        if (gainText != null)
        {
            notificationColor = gainText.color;
            SetGainAlpha(0f);
        }
    }

    private void OnEnable()
    {
        if (wallet == null)
        {
            Debug.LogError(
                "CoinCounterUI: wallet is not assigned noob", this);
            return;
        }

        displayedCoins = wallet.CoinAmount;
        targetCoins = wallet.CoinAmount;
        lastWalletAmount = wallet.CoinAmount;
        animationStartAmount = wallet.CoinAmount;
        currentCountSpeed = 0f;
        isInitializing = true;

        if (counterText != null)
            counterText.text = wallet.CoinAmount.ToString();

        if (gainText != null)
            SetGainAlpha(0f);

        wallet.CoinsChanged += UpdateCounter;

        //Wait until the save-loading process is done
        StartCoroutine(FinishInitialization());
    }

    private void Update()
    {
        //animate toward the new total
        if (!Mathf.Approximately(displayedCoins, targetCoins))
        {
            displayedCoins = Mathf.MoveTowards(
                displayedCoins,
                targetCoins,
                currentCountSpeed * Time.deltaTime
            );

            if (counterText != null)
            {
                counterText.text =
                    Mathf.RoundToInt(displayedCoins).ToString();
            }
        }

        //Fade out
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

    private System.Collections.IEnumerator FinishInitialization()
    {
        //Wait until the current frame finishes, allowing
        //SaveSystem.Start() to restore the saved balance
        yield return null;

        if (wallet != null)
        {
            displayedCoins = wallet.CoinAmount;
            targetCoins = wallet.CoinAmount;
            lastWalletAmount = wallet.CoinAmount;
            animationStartAmount = wallet.CoinAmount;

            if (counterText != null)
                counterText.text = wallet.CoinAmount.ToString();
        }

        isInitializing = false;
    }

    public void SyncWithWallet()
    {
        if (wallet == null)
            return;

        //Snap the UI directly to the actual balance
        displayedCoins = wallet.CoinAmount;
        targetCoins = wallet.CoinAmount;
        lastWalletAmount = wallet.CoinAmount;
        currentCountSpeed = 0f;

        if (counterText != null)
            counterText.text = wallet.CoinAmount.ToString();

        //Hide any leftover transaction notification
        gainTimer = 0f;
        SetGainAlpha(0f);
    }


    private void UpdateCounter(int newTotal)
    {
        if (isInitializing)
        {
            displayedCoins = newTotal;
            targetCoins = newTotal;
            lastWalletAmount = newTotal;
            animationStartAmount = newTotal;

            if (counterText != null)
                counterText.text = newTotal.ToString();

            return;
        }

        //Check whether the previous counting animation is still running
        bool wasAnimating = !Mathf.Approximately(displayedCoins, targetCoins);

        //If the previous animation finished, begin a new transaction sequence
        if (!wasAnimating)
            animationStartAmount = lastWalletAmount;

        lastWalletAmount = newTotal;
        targetCoins = newTotal;

        // Total net change since this counting sequence began
        int totalChange = newTotal - animationStartAmount;

        //Recalculate speed based on the distance to the latest target
        float remainingDistance = Mathf.Abs(targetCoins - displayedCoins);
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

        //Refresh the notification with the cumulative change
        if (totalChange != 0)
            ShowTransactionNotification(totalChange);
    }


    private void ShowTransactionNotification(int difference)
    {
        if (gainText == null)
            return;

        if (difference > 0)
        {
            gainText.text = $"+{difference}";
            notificationColor = positiveGainColor;
        }
        else
        {
            gainText.text = difference.ToString();
            notificationColor = negativeGainColor;
        }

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
        {
            wallet.CoinsChanged -= UpdateCounter;
        }
    }
}