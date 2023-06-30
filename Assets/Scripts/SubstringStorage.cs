using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnityEngine.Networking;
using System;
using System.Collections;

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

[System.Serializable]
public struct SubstringData
{
    public string Substring;
    public HashSet<string> Answers;
}

[System.Serializable]
public struct Substrings
{
    public SubstringData[] Easy;
    public SubstringData[] Medium;
    public SubstringData[] Hard;
}


public class SubstringStorage : MonoBehaviour
{
    [SerializeField] private int minimumAnswerCount = 150;
    private readonly Substrings _substrings = new();
    public Substrings Substrings { get => _substrings; }
    private readonly System.Random rng = new();

    private Dictionary<Difficulty, string> difficultyFile;
    private Dictionary<Difficulty, SubstringData[]> difficultyData;

    public int MinimumAnswerCount => minimumAnswerCount;

    private IEnumerator Start()
    {

        difficultyFile = new()
        {
            { Difficulty.Easy, "WordDataEasy.json" },
            { Difficulty.Medium, "WordDataMedium.json" },
            { Difficulty.Hard, "WordDataHard.json" },
        };

        difficultyData = new()
        {
            { Difficulty.Easy, _substrings.Easy },
            { Difficulty.Medium, _substrings.Medium },
            { Difficulty.Hard, _substrings.Hard },
        };

        yield return StartCoroutine(LoadData(Difficulty.Easy));
        yield return StartCoroutine(LoadData(Difficulty.Medium));
        yield return StartCoroutine(LoadData(Difficulty.Hard));
    }

    public SubstringData GetRandom(Difficulty difficulty)
    {
        SubstringData[] substrings = difficultyData[difficulty];

        return substrings[rng.Next(substrings.Length)];
    }

    private IEnumerator LoadData(Difficulty difficulty)
    {

        string jsonPath = Path.Combine(Application.streamingAssetsPath, difficultyFile[difficulty]);

        string json = "";
        if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.WebGLPlayer)
        {
            using UnityWebRequest webRequest = UnityWebRequest.Get(jsonPath);

            yield return webRequest.SendWebRequest();

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError("Error: " + webRequest.error);
                    yield break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError("HTTP Error: " + webRequest.error);
                    yield break;
                case UnityWebRequest.Result.Success:
                    Debug.Log("Received: " + webRequest.downloadHandler.text);
                    json = webRequest.downloadHandler.text;
                    break;
            }
        }

        else
        {
            json = File.ReadAllText(jsonPath);
        }

        difficultyData[difficulty] = JsonConvert.DeserializeObject<SubstringData[]>(json);
    }
}
