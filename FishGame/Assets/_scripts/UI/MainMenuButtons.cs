using UnityEngine;

public class MainMenuButtons : MonoBehaviour
{
    public void StartGame()
    {
        SceneLoader.Instance.LoadWorld();

    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
