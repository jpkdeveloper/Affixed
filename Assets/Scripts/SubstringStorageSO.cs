using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnityEngine.Networking;
using System;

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

[System.Serializable]
[CreateAssetMenu(menuName = "String Datafile")]
public class SubstringStorageSO : ScriptableObject
{
    [SerializeField] private int minimumAnswerCount = 150;
    private Substrings _substrings;
    public Substrings Substrings { get => _substrings; }
    private System.Random rng;

    public int MinimumAnswerCount => minimumAnswerCount;

    public async Task<bool> Load()
    {
        _substrings = new();
        Task<SubstringData[]> easyTask = LoadData(Difficulty.Easy);
        Task<SubstringData[]> mediumTask = LoadData(Difficulty.Medium);
        Task<SubstringData[]> hardTask = LoadData(Difficulty.Hard);
        rng = new();
        _substrings.Easy = await easyTask;
        _substrings.Medium = await mediumTask;
        _substrings.Hard = await hardTask;
        return true;
    }

    public SubstringData GetRandom(Difficulty difficulty)
    {
        SubstringData[] substrings = difficulty switch
        {
            Difficulty.Easy => Substrings.Easy,
            Difficulty.Medium => Substrings.Medium,
            Difficulty.Hard => Substrings.Hard,
            _ => throw new NotImplementedException(),
        };
        return substrings[rng.Next(substrings.Length)];
    }

    private async Task<SubstringData[]> LoadData(Difficulty difficulty)
    {
        string filename = difficulty switch
        {
            Difficulty.Easy => "WordDataEasy.json",
            Difficulty.Medium => "WordDataMedium.json",
            Difficulty.Hard => "WordDataHard.json",
            _ => throw new NotImplementedException(),
        };
        string jsonPath = Path.Combine(Application.streamingAssetsPath, filename);

        string json = "";
        if (Application.platform == RuntimePlatform.Android)
        {
            using UnityWebRequest webRequest = UnityWebRequest.Get(jsonPath);

            var request = webRequest.SendWebRequest();
            while (!request.isDone)
            {
                await System.Threading.Tasks.Task.Delay(50);
            }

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
                    json = webRequest.downloadHandler.text;
                    break;
            }
        }
        else
        {
            json = File.ReadAllText(jsonPath);
        }

        //stringWrapper = JsonUtility.FromJson<SubstringWrapper>(json);

        SubstringData[] substrings = null;
        await System.Threading.Tasks.Task.Factory.StartNew(() => {
            substrings = JsonConvert.DeserializeObject<SubstringData[]>(json);
        });

        if (substrings == null)
        {
            return null;
        }

        Debug.Log("(1)Amount of strings: " + substrings.Length);

        Debug.Log("CHECK1 :" + substrings[0].Substring);
        Debug.Log("CHECK2 :" + substrings[1].Substring);
        Debug.Log("CHECK3 :" + substrings[2].Substring);

        Debug.Log("(2)Amount of strings: " + substrings.Length);
        //}
        //else
        //{
        //    Debug.LogError("File does not exist");
        //    LoadState = LoadState.Failed;
        //    return false;
        //}

        return substrings;
    }
}
