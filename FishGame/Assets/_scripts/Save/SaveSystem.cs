using System.IO;
using System.Linq;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem instance;
    private string savePath;

    private ISaveable[] saveables;

    // Minimum seconds between saves
    public float minSaveInterval = 1f;
    private float lastSaveTime = float.NegativeInfinity;
    private bool savePending;
    public static string SaveFilePath => Path.Combine(Application.persistentDataPath, "savefile.json");

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        savePath = Path.Combine(Application.persistentDataPath, "savefile.json");

        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
    }
    public static void DeleteSaveFile()
    {
        try
        {
            if (File.Exists(SaveFilePath)) File.Delete(SaveFilePath);

            string tempFilePath = SaveFilePath + ".tmp";   // leftover from atomic write
            if (File.Exists(tempFilePath)) File.Delete(tempFilePath);

            Debug.Log("Save file deleted.");
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"Failed to delete save: {exception.Message}");
        }
    }
    void Start()
    {
        saveables = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<ISaveable>().ToArray();
        LoadGame();

        Debug.Log("Saveables found: " + saveables.Length);
        foreach (var saveable in saveables) Debug.Log(" - " + saveable.GetType().Name);
    }

    void Update()
    {
        // Run a throttled save once the interval has passed
        if (savePending && TimeSinceLastSave() >= minSaveInterval)
        {
            WriteSave();
        }
    }

    public void SaveGameData(SaveData data)
    {
        try
        {
            // convert C# object data into a JSON string.
            string json = JsonUtility.ToJson(data, true);

            // 2. Write the JSON string to the file path
            File.WriteAllText(savePath, json);
            Debug.Log($"Game saved successfully to: {savePath}");
        }
        catch (IOException e)
        {
            Debug.LogError($"Failed to save game data: {e.Message}");
        }
    }

    public SaveData LoadGameData()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save file found, starting fresh.");
            return new SaveData();
        }

        try
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            return data ?? new SaveData();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load game data: {e.Message}");
            return new SaveData();
        }
    }

    public void DeleteSave()
    {
        try
        {
            if (File.Exists(savePath))
                File.Delete(savePath);
            Debug.Log("Save file deleted.");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to delete save: {e.Message}");
        }
    }

    public static bool HasSaveFile()
    {
        return File.Exists(SaveFilePath);
    }

    [ContextMenu("Clear Save")]
    public void ResetGame()
    {
        DeleteSave();
        savePending = false;
        SaveData fresh = new SaveData();

        //push default values when clearing save
        foreach (var s in saveables) s.Load(fresh);
    }

    public void LoadGame()
    {
        SaveData data = LoadGameData();

        foreach (var item in saveables)
        {
            item.Load(data);
        }
    }

    // Saves now, or queues one save if called too soon after the last
    [ContextMenu("Save")]
    public void SaveGame()
    {
        if (TimeSinceLastSave() < minSaveInterval)
        {
            savePending = true;
            return;
        }

        WriteSave();
    }

    // Saves immediately unless we just saved and nothing is queued
    public void FlushSave()
    {
        if (!savePending && TimeSinceLastSave() < minSaveInterval) return;

        WriteSave();
    }

    private void WriteSave()
    {
        // Blocks every save path: SaveGame, the queued save in Update, and FlushSave on pause/quit
        if (TutorialManager.instance != null && TutorialManager.instance.IsTutorialRunning)
        {
            savePending = false;
            return;
        }

        SaveData data = new SaveData();

        foreach (var item in saveables)
        {
            item.Save(data);
        }
        SaveGameData(data);

        lastSaveTime = Time.realtimeSinceStartup;
        savePending = false;
    }

    private float TimeSinceLastSave()
    {
        return Time.realtimeSinceStartup - lastSaveTime;
    }

    //Save Events

    public void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            FlushSave();
        }
    }

    public void OnApplicationQuit()
    {
        FlushSave();
    }
}