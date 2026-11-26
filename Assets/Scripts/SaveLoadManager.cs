using UnityEngine;
using System.IO;
using System.Runtime.InteropServices;

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance;

    public SaveData saveData = new();

    public const string SaveDirectory = "idbfs/affix/";
    public const string FileName = "scores.json";

    static string fullPath;
    static string directory;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SyncFiles();
#endif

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

        fullPath = SaveDirectory + FileName;
        directory = SaveDirectory;

        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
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

#if UNITY_WEBGL && !UNITY_EDITOR
        SyncFiles();
#endif

        return true;
    }

    public bool LoadGame()
    {

        SaveData tempData = null;

        if (File.Exists(fullPath))
        {
            try
            {
                string json = File.ReadAllText(fullPath);
                tempData = JsonUtility.FromJson<SaveData>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Could not read save file, using defaults: " + e.Message);
            }
        }

        else
        {
            Debug.LogError("Save file does not exists");
            return false;
        }

        // Corrupt/empty save: keep the default data instead of null
        if (tempData == null) return false;

        // Repair anything missing so the rest of the game never hits a null
        tempData.casualTopScore ??= new("Casual", 0, 0, 0);
        tempData.normalTopScore ??= new("Normal", 0, 0, 0);
        tempData.advanceTopScore ??= new("Advance", 0, 0, 0);

        const int ScoreSlots = 6;
        if (tempData.previousScores == null || tempData.previousScores.Length != ScoreSlots)
        {
            var fixedScores = new ScoreTuple[ScoreSlots];
            for (int i = 0; i < ScoreSlots; i++)
            {
                fixedScores[i] = tempData.previousScores != null && i < tempData.previousScores.Length
                    ? tempData.previousScores[i] : null;
            }
            tempData.previousScores = fixedScores;
        }

        for (int i = 0; i < ScoreSlots; i++)
        {
            tempData.previousScores[i] ??= new ScoreTuple();
        }

        saveData = tempData;
        return true;
    }
}
