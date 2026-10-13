using System.IO;
using UnityEditor.Overlays;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    private string savePath;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        savePath = Path.Combine(Application.persistentDataPath, "savefile.json");
    }

    public void SaveGame(SaveData data)
    {
        try
        {
            // 1. Convert C# object data into a JSON string. 
            // Setting the second parameter to 'true' enables pretty-printing (readable formatting).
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

    // Update is called once per frame
    void Update()
    {

    }
}
