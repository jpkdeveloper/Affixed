using UnityEngine;
using System.IO;

public static class SaveLoadManager
{
    public static SaveData CurrentSaveData = new();

    public const string SaveDirectory = "/data/";
    public const string FileName = "scores.txt";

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

        LoadGame();

        GameModeController.Instance.SaveData = CurrentSaveData;
        GameModeController.Instance.UpdateScoresPage();
    }

    public static bool Save()
    {
        string json = JsonUtility.ToJson(CurrentSaveData, true);

        File.WriteAllText(directory + FileName, json);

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

        CurrentSaveData = tempData;
        return true;
    }
}
