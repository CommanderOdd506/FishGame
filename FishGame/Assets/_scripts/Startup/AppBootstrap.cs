using UnityEngine;

// Runs once at app launch before the first scene loads, no GameObject needed.
// Also runs when pressing Play in any scene in the editor.
public static class AppBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        // Turn off vsync so targetFrameRate is respected
        QualitySettings.vSyncCount = 0;

        // Mobile defaults to 30 fps without this
        //Application.targetFrameRate = PlayerPrefs.GetInt(SettingsKeys.TargetFps, SettingsKeys.DefaultFps);

        // Keep the screen awake, UIManager can change this for menus if wanted
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        // No log spam in release builds (editor and development builds still log)
        Debug.unityLogger.logEnabled = Debug.isDebugBuild;
    }
}