using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.IO.Compression;
using UnityEngine.Networking;
using System;
using System.Collections;
using Better.StreamingAssets;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;

public enum Difficulty
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}

[Serializable]
public struct DifficultyData
{
    public int difficulty;
    [SerializeField]
    public string[] substrings;
}

[Serializable]
public struct SubstringRawData
{
    public string substring;
    public int difficulty;
    [SerializeField]
    public string[] answers;
}

public struct SubstringData
{
    public string substring;
    public int difficulty;
    public HashSet<string> answers;
}

public class SubstringStorage : MonoBehaviour
{
    // "Global" instance
    public static SubstringStorage Instance;

    [InspectorButton("OnSerializeSubstringData")]
    public bool serialize;

    public int MinimumAnswerCount => minimumAnswerCount;

    [SerializeField] private int minimumAnswerCount = 150;

    private readonly System.Random rng = new();
    private readonly string[] difficultyFilenames =
    {
        "difficulty_0",
        "difficulty_1",
        "difficulty_2"
    };
    private DifficultyData[] difficultyData;

    private Difficulty currentDifficulty = Difficulty.Medium;
    private SubstringData[] nextSubstrings;

    public bool HasLoaded => hasLoaded;
    private bool hasLoaded = false;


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
    }

    public void StartLoadDifficulties()
    {
        nextSubstrings = new SubstringData[difficultyFilenames.Length];
        difficultyData = new DifficultyData[difficultyFilenames.Length];

        StartCoroutine(LoadDifficultyCoroutine(Difficulty.Easy));
        StartCoroutine(LoadDifficultyCoroutine(Difficulty.Medium));
        StartCoroutine(LoadDifficultyCoroutine(Difficulty.Hard));

        hasLoaded = true;

    }

    public IEnumerator LoadDifficultyCoroutine(Difficulty difficulty)
    {

        string filePath = Path.Combine(Application.streamingAssetsPath, difficultyFilenames[(int)difficulty] + ".bytes");
        UnityWebRequest request = UnityWebRequest.Get(filePath);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Stream fileStream = new MemoryStream(request.downloadHandler.data);
            BinaryFormatter bf = new();
            difficultyData[(int)difficulty] = (DifficultyData)bf.Deserialize(fileStream);

        }

        else
        {
            Debug.LogError("Failed to load file: " + request.error);
        }
    }

    public void SetDifficulty(Difficulty difficulty)
    {
        currentDifficulty = difficulty;
    }

    public IEnumerator LoadNextSubstring(Action<SubstringData> callback)
    {
        string substring = difficultyData[(int)currentDifficulty].substrings[rng.Next(difficultyData[(int)currentDifficulty].substrings.Length)];
        string filePath = Path.Combine(Application.streamingAssetsPath, "substrings", substring + "_.bytes");

        UnityWebRequest request = UnityWebRequest.Get(filePath);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            BinaryFormatter bf = new BinaryFormatter();
            SubstringRawData substringRawData = (SubstringRawData)bf.Deserialize(new MemoryStream(request.downloadHandler.data));

            callback?.Invoke(nextSubstrings[(int)currentDifficulty] = new()
            {
                substring = substringRawData.substring,
                difficulty = substringRawData.difficulty,
                answers = new(substringRawData.answers)
            });
        }

        else
        {
            Debug.LogError("Failed to load next substring: " + request.error);
        }

    }


    private void OnSerializeSubstringData()
    {
        Debug.Log("Starting serialization...");
        foreach (string difficultyFilename in difficultyFilenames)
        {
            string jsonString = File.ReadAllText(Path.Combine("SubstringData", "data", difficultyFilename + ".json"));
            DifficultyData difficultyData = JsonUtility.FromJson<DifficultyData>(jsonString);
            FileStream fs = new(Path.Combine("Assets", "StreamingAssets", difficultyFilename + ".bytes"), FileMode.Create);
            BinaryFormatter bf = new();
            bf.Serialize(fs, difficultyData);
            fs.Close();
        }

        string substringJsonDir = Path.Combine("SubstringData", "data", "substrings");
        string[] substringJsonFiles = Directory.GetFiles(substringJsonDir, "*.json", SearchOption.TopDirectoryOnly);
        foreach (string substringJsonFile in substringJsonFiles)
        {
            string jsonString = File.ReadAllText(substringJsonFile);
            SubstringRawData substringRawData = JsonUtility.FromJson<SubstringRawData>(jsonString);
            FileStream fs = new(Path.Combine("Assets", "StreamingAssets", "substrings", substringRawData.substring + "_.bytes"), FileMode.Create);
            BinaryFormatter bf = new();
            bf.Serialize(fs, substringRawData);
            fs.Close();
        }
        Debug.Log("Serialization completed.");
    }
}
