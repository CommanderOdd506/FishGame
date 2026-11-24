using UnityEditor;
using UnityEngine;

public static class SaveDebugMenu
{
    [MenuItem("Tools/Save/Delete Save File")]
    private static void DeleteSave()
    {
        SaveSystem.DeleteSaveFile();
    }

    [MenuItem("Tools/Save/Open Save Folder")]
    private static void OpenSaveFolder()
    {
        EditorUtility.RevealInFinder(Application.persistentDataPath);
    }
}