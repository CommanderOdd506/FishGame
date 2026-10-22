using TMPro;
using UnityEngine;
public class RepCounter : MonoBehaviour
{
    public TextMeshProUGUI[] counterText;
    void Start()
    {
        PlayerWallet.instance.ReputationChanged += UpdateCounter;
        UpdateCounter(PlayerWallet.instance.ReputationAmount);
    }

    private void OnDestroy()
    {
        PlayerWallet.instance.ReputationChanged -= UpdateCounter;
    }
    private void UpdateCounter(int counter)
    {
        if (counterText != null)
        {
            foreach (var item in counterText)
            {
                item.text = counter.ToString();
            }
        }
    }
}
