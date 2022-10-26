using UnityEngine;
using System.IO;

public static class SaveLoadManager
{
    public static SaveData saveData = new();

    public const string SaveDirectory = "/data/";
    public const string FileName = "scores.json";

    static readonly string fullPath;
    static readonly string directory;

    static SaveLoadManager()
    {
        fullPath = Application.persistentDataPath + SaveDirectory + FileName;
        directory = Application.persistentDataPath + SaveDirectory;

        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if(!File.Exists(fullPath))
        {
            Save();
        }

        Debug.Log(fullPath);
    }

    public static bool Save()
    {
        string json = JsonUtility.ToJson(saveData, true);

        File.WriteAllText(fullPath, json);

        //GUIUtility.systemCopyBuffer = dir + FileName;

        return true;
    }

    public static bool LoadGame()
    {

        SaveData tempData;

        if (File.Exists(fullPath))
        {
            string json = File.ReadAllText(fullPath);
            tempData = JsonUtility.FromJson<SaveData>(json);
        }

        else
        {
            Debug.LogError("Save file does not exists");
            return false;
        }

        Debug.Log("SAVE PATH IS: " + fullPath);

        saveData = tempData;
        return true;
    }
}
