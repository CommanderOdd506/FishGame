using TMPro;
using UnityEngine;
public class CoinCounterUI : MonoBehaviour
{
    public PlayerWallet wallet;
    public TextMeshProUGUI counterText;
    void Start()
    {
        wallet.CoinsChanged += UpdateCounter;
        UpdateCounter(wallet.CoinAmount);
    }

    private void UpdateCounter(int counter)
    {
        if (counterText != null)
        {
            counterText.text = counter.ToString();
        }
    }
}
