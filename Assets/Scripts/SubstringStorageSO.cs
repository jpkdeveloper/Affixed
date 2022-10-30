using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnityEngine.Networking;
using System;

[System.Serializable]
public class SubstringData
{
    public string Substring { get; set; }
    public int AnswerCount { get; set; }
    public List<string> Answers { get; set; }
}

[System.Serializable]
[CreateAssetMenu(menuName = "String Datafile")]
public class SubstringStorageSO : ScriptableObject
{
    [SerializeField] private int minimumAnswerCount = 150;
    [SerializeField] public List<SubstringData> substringList;

    public int MinimumAnswerCount => minimumAnswerCount;
    public List<SubstringData> SubstringList => substringList;

    public async Task<bool> LoadDataFromJson()
    {
        return await System.Threading.Tasks.Task.Factory.StartNew(() =>
        {
            Debug.Log("~~ LoadDataFromJson");

            //if (File.Exists(jsonFilePath))
            //{
            Debug.Log("FILE EXISTS");

            string jsonPath = Path.Combine(Application.streamingAssetsPath, "substrings.json");

            string json = "";
            if (Application.platform == RuntimePlatform.Android)
            {
                using UnityWebRequest webRequest = UnityWebRequest.Get(jsonPath);

                var request = webRequest.SendWebRequest();
                while (!request.isDone)
                {
                    System.Threading.Tasks.Task.Delay(50);
                }

                switch (webRequest.result)
                {
                    case UnityWebRequest.Result.ConnectionError:
                    case UnityWebRequest.Result.DataProcessingError:
                        Debug.LogError("Error: " + webRequest.error);
                        return false;
                    case UnityWebRequest.Result.ProtocolError:
                        Debug.LogError("HTTP Error: " + webRequest.error);
                        return false;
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

            substringList = JsonConvert.DeserializeObject<List<SubstringData>>(json);

            Debug.Log("(1)Amount of strings: " + substringList.Count);

            Debug.Log("CHECK1 :" + substringList[0].Substring);
            Debug.Log("CHECK2 :" + substringList[1].Substring);
            Debug.Log("CHECK3 :" + substringList[2].Substring);

            for (int i = 0; i < substringList.Count; ++i)
            {
                if (substringList[i].AnswerCount < minimumAnswerCount)
                {
                    substringList.RemoveRange(i, substringList.Count - i);
                    break;
                }
            }

            Debug.Log("(2)Amount of strings: " + substringList.Count);
            //}
            //else
            //{
            //    Debug.LogError("File does not exist");
            //    LoadState = LoadState.Failed;
            //    return false;
            //}

            return true;
        });
    }
}
