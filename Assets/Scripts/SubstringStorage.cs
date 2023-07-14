using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.IO.Compression;
using UnityEngine.Networking;
using System;
using System.Collections;

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

[Serializable]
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

[Serializable]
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
        difficultyData = JsonUtility.FromJson<DifficultyData>(jsonString);
    }

    public SubstringData LoadRandomSubstring()
    {
        string substring = difficultyData.substrings[rng.Next(difficultyData.substrings.Count)];
        string zipPath = Path.Combine("substrings", substring+"_.zip");
        string jsonString = ParseJsonZip(zipPath);
        SubstringRawData substringRawData = JsonUtility.FromJson<SubstringRawData>(jsonString);

        SubstringData substringData = new()
        {
            substring = substringRawData.substring,
            difficulty = substringRawData.difficulty,
            answers = new(substringRawData.answers)
        };

        return substringData;
    }

    private IEnumerator SendRequest(string url)
    {
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            // handle failure
        }
        else
        {
            try
            {
                // entire file is returned via downloadHandler
                //string fileContents = request.downloadHandler.text;
                // or
                //byte[] fileContents = request.downloadHandler.data;

                // do whatever you need to do with the file contents
                if (loadAsset(fileContents))
                    isAssetRead = true;
            }
            catch (Exception ex)
            {
                // handle failure
            }
        }
    }

    // zipFilePath must be a path relative to the StreamingAssets folder
    private string ParseJsonZip(string zipFilePath)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        UnityWebRequest webRequest = UnityWebRequest.Get(Application.streamingAssetsPath+"/"+zipFilePath);
        var request = webRequest.SendWebRequest();
        while (!request.isDone);
        switch (webRequest.result)
        {
            case UnityWebRequest.Result.ConnectionError:
            case UnityWebRequest.Result.DataProcessingError:
                Debug.LogError("Error: " + webRequest.error);
                return null;
            case UnityWebRequest.Result.ProtocolError:
                Debug.LogError("HTTP Error: " + webRequest.error);
                return null;
            case UnityWebRequest.Result.Success:
                Debug.Log("Received: " + webRequest.downloadHandler.text);
                zipData = webRequest.downloadHandler.data;
                break;
        }
#else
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
#endif
    }
}
