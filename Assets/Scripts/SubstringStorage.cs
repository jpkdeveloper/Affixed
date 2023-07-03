using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.IO.Compression;
using System.Runtime.InteropServices.ComTypes;

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

public struct DifficultyData
{
    public int difficulty;
    public List<string> substrings;
}

public struct SubstringData
{
    public string substring;
    public int difficulty;
    public HashSet<string> answers;
}

public struct SubstringRawData
{
    public string substring;
    public int difficulty;
    public List<string> answers;
}

public class SubstringStorage : MonoBehaviour
{
    public int MinimumAnswerCount => minimumAnswerCount;

    [SerializeField] private int minimumAnswerCount = 150;

    private readonly System.Random rng = new();
    private Dictionary<Difficulty, string> difficultyFile;
    private DifficultyData difficultyData;

    private void Start()
    {
        BetterStreamingAssets.Initialize();

        difficultyFile = new()
        {
            { Difficulty.Easy, "difficulty_0.zip" },
            { Difficulty.Medium, "difficulty_1.zip" },
            { Difficulty.Hard, "difficulty_2.zip" },
        };
    }

    public void LoadDifficulty(Difficulty difficulty)
    {
        string zipPath = Path.Combine(difficultyFile[difficulty]);
        string jsonString = ParseJsonZip(zipPath);
        difficultyData = JsonConvert.DeserializeObject<DifficultyData>(jsonString);
    }

    public SubstringData LoadRandomSubstring()
    {
        string substring = difficultyData.substrings[rng.Next(difficultyData.substrings.Count)];
        string zipPath = Path.Combine("substrings", substring+"_.zip");
        string jsonString = ParseJsonZip(zipPath);
        SubstringRawData substringRawData = JsonConvert.DeserializeObject<SubstringRawData>(jsonString);

        SubstringData substringData = new()
        {
            substring = substringRawData.substring,
            difficulty = substringRawData.difficulty,
            answers = new(substringRawData.answers)
        };

        return substringData;
    }

    // zipFilePath must be a path relative to the StreamingAssets folder
    private string ParseJsonZip(string zipFilePath)
    {
        if (!BetterStreamingAssets.FileExists(zipFilePath))
        {
            Debug.LogErrorFormat("Streaming asset not found: {0}", zipFilePath);
            return null;
        }

        byte[] zipData = BetterStreamingAssets.ReadAllBytes(zipFilePath);
        MemoryStream zipStream = new(zipData);
        using ZipArchive archive = new(zipStream);
        Stream jsonFileStream = archive.Entries[0].Open();
        using StreamReader reader = new(jsonFileStream);
        return reader.ReadToEnd();
    }
}
