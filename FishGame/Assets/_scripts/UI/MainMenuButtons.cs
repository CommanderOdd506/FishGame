using UnityEngine;

public class MainMenuButtons : MonoBehaviour
{
    public Animator cameraAnimator;
    public GameObject mainMenuUI;
    public GameObject creditsMenuUI;

    public void StartGame()
    {
        SceneLoader.Instance.LoadWorld();
    }

    public void StartNewGame()
    {
        SaveSystem.DeleteSaveFile();   // wipes progress, PlayerPrefs settings untouched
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