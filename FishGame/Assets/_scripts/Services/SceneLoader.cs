using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [Header("Scene Names (must match Build Settings)")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string environmentSceneName = "Environment";
    [SerializeField] private string gameplaySceneName = "Gameplay";

    public event Action WorldReady;
    public event Action WorldUnloading;

    public bool IsWorldReady { get; private set; }
    public bool IsLoading { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void LoadWorld()
    {
        if (IsLoading || IsWorldReady) return;
        StartCoroutine(LoadWorldRoutine());
    }

    public void ReturnToMainMenu()
    {
        if (IsLoading) return;
        StartCoroutine(ReturnToMainMenuRoutine());
    }

    private IEnumerator LoadWorldRoutine()
    {
        IsLoading = true;
        yield return new WaitForSeconds(1f);
        yield return LoadSceneIfNeeded(environmentSceneName);
        yield return LoadSceneIfNeeded(gameplaySceneName);

        SceneManager.SetActiveScene(SceneManager.GetSceneByName(environmentSceneName));

        yield return UnloadSceneIfLoaded(mainMenuSceneName);

        IsLoading = false;
        IsWorldReady = true;
        WorldReady?.Invoke();
    }

    private IEnumerator ReturnToMainMenuRoutine()
    {
        IsLoading = true;

        IsWorldReady = false;
        WorldUnloading?.Invoke();

        yield return LoadSceneIfNeeded(mainMenuSceneName);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(mainMenuSceneName));

        yield return UnloadSceneIfLoaded(gameplaySceneName);
        yield return UnloadSceneIfLoaded(environmentSceneName);

        IsLoading = false;
    }

    private IEnumerator LoadSceneIfNeeded(string sceneName)
    {
        //if the scene is loaded already return
        if (SceneManager.GetSceneByName(sceneName).isLoaded) yield break;

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        if (loadOperation == null)
        {
            Debug.LogError($"SceneLoader: Could not load '{sceneName}'. Is it in Build Settings?");
            yield break;
        }

        yield return loadOperation;
    }

    private IEnumerator UnloadSceneIfLoaded(string sceneName)
    {
        Scene sceneToUnload = SceneManager.GetSceneByName(sceneName);
        if (!sceneToUnload.isLoaded) yield break;

        AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(sceneToUnload);
        if (unloadOperation != null)
        {
            yield return unloadOperation;
        }
    }
}