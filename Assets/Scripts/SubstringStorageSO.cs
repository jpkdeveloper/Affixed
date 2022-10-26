using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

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
    [SerializeField] private string jsonFilePath = "";
    [SerializeField] private int minimumAnswerCount = 150;
    List<SubstringData> substringList;

    public string JsonFilePath => jsonFilePath;
    public int MinimumAnswerCount => minimumAnswerCount;
    public List<SubstringData> SubstringList => substringList;


    public bool LoadDataFromJson()
    {

        if (File.Exists(jsonFilePath))
        {
            Debug.Log("FILE EXISTS");
            string json = File.ReadAllText(jsonFilePath);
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
        }

        else
        {
            Debug.LogError("File does not exists");
            return false;
        }

        return true;
    }
}
