using UnityEngine;
using System.IO;
using System.Runtime.InteropServices;

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance;

    public SaveData saveData = new();

    public const string SaveDirectory = "/data/";
    public const string FileName = "scores.json";

    static string fullPath;
    static string directory;

    [DllImport("__Internal")]
    private static extern void SyncFiles();
    //

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }

        else
        {
            DontDestroyOnLoad(gameObject);
            // Save an internal reference to the first instance of this class
            Instance = this;
        }

        fullPath = Application.persistentDataPath + SaveDirectory + FileName;
        directory = Application.persistentDataPath + SaveDirectory;

        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
            SyncFiles();
        }

        if(!File.Exists(fullPath))
        {
            Save();
        }
    }

    public bool Save()
    {
        string json = JsonUtility.ToJson(saveData, true);

        File.WriteAllText(fullPath, json);
        SyncFiles();

        return true;
    }

    public bool LoadGame()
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

        saveData = tempData;
        return true;
    }
}
