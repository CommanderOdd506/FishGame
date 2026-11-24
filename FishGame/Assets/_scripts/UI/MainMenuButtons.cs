using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MainMenuButtons : MonoBehaviour
{
    public Animator cameraAnimator;
    public GameObject mainMenuUI;
    public GameObject creditsMenuUI;

    public Button loadGameButton;
    public GatedConfirmPopup newGamePopup;

    [SerializeField] private UnityEvent onNewGame;

    void Start()
    {
        RefreshLoadButton();
    }

    void RefreshLoadButton()
    {
        bool hasSave = SaveSystem.HasSaveFile();
        loadGameButton.interactable = hasSave;
        Debug.Log($"Load button interactable: {hasSave}");
    }

    public void StartGame()
    {
        SceneLoader.Instance.LoadWorld();
    }

    // New Game button's OnClick points here
    public void OnNewGameClicked()
    {
        if (SaveSystem.HasSaveFile())
            newGamePopup.Open();    // there's progress to lose, so confirm
        else
            StartNewGame();         // nothing to lose, skip the popup
    }

    public void StartNewGame()
    {
        onNewGame.Invoke();
        SaveSystem.DeleteSaveFile();   // wipes progress, PlayerPrefs settings untouched
        Invoke("LoadWorldOnDelay", 1f);
    }

    public void LoadWorldOnDelay()
    {
        SceneLoader.Instance.LoadWorld();
    }

    public void ShowCredits()
    {
        cameraAnimator.SetTrigger("ShowCredits");
        mainMenuUI.SetActive(false);
        Invoke("ShowCreditsOnDelay", .6f);
    }

    public void HideCredits()
    {
        cameraAnimator.SetTrigger("HideCredits");
        creditsMenuUI.SetActive(false);
        Invoke("ShowMainOnDelay", .6f);
    }

    void ShowCreditsOnDelay()
    {
        creditsMenuUI.SetActive(true);
    }

    void ShowMainOnDelay()
    {
        mainMenuUI.SetActive(true);
        RefreshLoadButton();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}