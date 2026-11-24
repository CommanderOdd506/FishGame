using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GatedConfirmPopup : MonoBehaviour
{
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Slider gateSlider;
    [SerializeField] private float gateDurationSeconds = 1.5f;

    [SerializeField] private UnityEvent onConfirmed;

    private float timeRemaining;

    private void Awake()
    {
        confirmButton.onClick.AddListener(HandleConfirmClicked);
        backButton.onClick.AddListener(Close);

        gateSlider.interactable = false;   // player can't drag it
        gateSlider.minValue = 0f;
        gateSlider.maxValue = 1f;
    }

    public void Open()
    {
        gameObject.SetActive(true);
        timeRemaining = gateDurationSeconds;
        gateSlider.value = 1f;
        gateSlider.gameObject.SetActive(true);
        confirmButton.interactable = false;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (confirmButton.interactable) return;

        // Unscaled so it still counts down if timeScale is 0 in menus
        timeRemaining -= Time.unscaledDeltaTime;
        gateSlider.value = Mathf.Clamp01(timeRemaining / gateDurationSeconds);

        if (timeRemaining <= 0f)
        {
            confirmButton.interactable = true;
            gateSlider.gameObject.SetActive(false);   // reveal the button underneath
        }
    }

    private void HandleConfirmClicked()
    {
        if (!confirmButton.interactable) return;
        confirmButton.interactable = false;   // block double-taps during scene load
        onConfirmed.Invoke();
    }
}