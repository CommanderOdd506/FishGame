using System.IO;
using System.Linq;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem instance;
    private string savePath;

    private ISaveable[] saveables;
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

    void Start()
    {
        saveables = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<ISaveable>().ToArray();
        LoadGame();

        Debug.Log("Saveables found: " + saveables.Length);
        foreach (var saveable in saveables) Debug.Log(" - " + saveable.GetType().Name);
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

    [ContextMenu("Clear Save")]
    public void ResetGame()
    {
        DeleteSave();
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

    [ContextMenu("Save")]
    public void SaveGame()
    {
        SaveData data = new SaveData();

        foreach (var item in saveables)
        {
            item.Save(data);
        }
        SaveGameData(data);
    }

    //Save Events

    public void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SaveGame();
        }
    }

    public void OnApplicationQuit()
    {
        SaveGame();
    }
}
