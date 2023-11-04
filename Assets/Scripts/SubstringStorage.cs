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
    Easy=0,
    Medium=1,
    Hard=2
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
    private Task[] loadDifficultyTasks;
    private Task[] loadNextSubstringTasks;
    private SubstringData[] nextSubstrings;

    private void Awake()
    {
        BetterStreamingAssets.Initialize();
        loadDifficultyTasks = StartLoadDifficulties();
    }

    public Task[] StartLoadDifficulties()
    {
        loadNextSubstringTasks = new Task[difficultyFilenames.Length];
        nextSubstrings = new SubstringData[difficultyFilenames.Length];
        difficultyData = new DifficultyData[difficultyFilenames.Length];
        return new Task[]
        {
            LoadDifficulty(Difficulty.Easy),
            LoadDifficulty(Difficulty.Medium),
            LoadDifficulty(Difficulty.Hard),
        };
    }

    public async Task LoadDifficulty(Difficulty difficulty)
    {
        await Task.Run(() =>
        {
            Stream fileStream = BetterStreamingAssets.OpenRead(difficultyFilenames[(int)difficulty]+".bytes");
            BinaryFormatter bf = new();
            difficultyData[(int)difficulty] = (DifficultyData)bf.Deserialize(fileStream);
            loadNextSubstringTasks[(int)difficulty] = LoadNextSubstringAsync(difficulty);
        });
    }

    public void SetDifficulty(Difficulty difficulty) {
        currentDifficulty = difficulty;
    }

    private async Task LoadNextSubstringAsync(Difficulty difficulty)
    {
        await Task.Run(() =>
        {
            string substring = difficultyData[(int)difficulty].substrings[rng.Next(difficultyData[(int)difficulty].substrings.Length)];
            Stream fileStream = BetterStreamingAssets.OpenRead(Path.Combine("substrings", substring+"_.bytes"));
            BinaryFormatter bf = new();
            SubstringRawData substringRawData = (SubstringRawData)bf.Deserialize(fileStream);
            nextSubstrings[(int)difficulty] = new SubstringData()
            {
                substring = substringRawData.substring,
                difficulty = substringRawData.difficulty,
                answers = new(substringRawData.answers)
            };
        });
    }

    public async Task<SubstringData> GetNextSubstringAsync()
    {
        await loadDifficultyTasks[(int)currentDifficulty];
        await loadNextSubstringTasks[(int)currentDifficulty];
        SubstringData currentSubstring = nextSubstrings[(int)currentDifficulty];
        loadNextSubstringTasks[(int)currentDifficulty] = LoadNextSubstringAsync(currentDifficulty);
        return currentSubstring;
    }

    private void OnSerializeSubstringData()
    {
        Debug.Log("Starting serialization...");
        foreach (string difficultyFilename in difficultyFilenames)
        {
            string jsonString = File.ReadAllText(Path.Combine("SubstringData", "data", difficultyFilename+".json"));
            DifficultyData difficultyData = JsonUtility.FromJson<DifficultyData>(jsonString);
            FileStream fs = new(Path.Combine("Assets", "StreamingAssets", difficultyFilename+".bytes"), FileMode.Create);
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
            FileStream fs = new(Path.Combine("Assets", "StreamingAssets", "substrings", substringRawData.substring+"_.bytes"), FileMode.Create);
            BinaryFormatter bf = new();
            bf.Serialize(fs, substringRawData);
            fs.Close();
        }
        Debug.Log("Serialization completed.");
    }
}
