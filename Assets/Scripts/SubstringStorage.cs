using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.IO.Compression;
using UnityEngine.Networking;
using System;
using System.Collections;
using Better.StreamingAssets;
using System.Runtime.Serialization.Formatters.Binary;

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

    string assetsPath;
    string assetBundlePath;
    AssetBundle bundleRef;
    string bundleStringsPath;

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

        assetsPath = Application.streamingAssetsPath;

        assetBundlePath = Path.Combine(assetsPath, "substrings");
        bundleStringsPath = "assets/substrings/";
    }

    public IEnumerator StartLoadDifficulties()
    {
        yield return LoadSubstringBundle();
        nextSubstrings = new SubstringData[difficultyFilenames.Length];
        difficultyData = new DifficultyData[difficultyFilenames.Length];

        yield return StartCoroutine(LoadDifficultyCoroutine(Difficulty.Easy));
        yield return StartCoroutine(LoadDifficultyCoroutine(Difficulty.Medium));
        yield return StartCoroutine(LoadDifficultyCoroutine(Difficulty.Hard));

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

    public SubstringData LoadNextSubstring()
    {
        string[] pool = difficultyData?[(int)currentDifficulty].substrings;

        if (bundleRef != null && pool != null && pool.Length > 0)
        {
            // Retry a few times in case a substring is missing from the bundle or fails to load
            for (int attempt = 0; attempt < 10; attempt++)
            {
                string substring = pool[rng.Next(pool.Length)];

                try
                {
                    TextAsset text = bundleRef.LoadAsset<TextAsset>(bundleStringsPath + substring + "_.bytes");
                    if (text == null)
                    {
                        Debug.LogWarning("Missing substring asset: " + substring);
                        continue;
                    }

                    BinaryFormatter bf = new BinaryFormatter();
                    SubstringRawData substringRawData = (SubstringRawData)bf.Deserialize(new MemoryStream(text.bytes));

                    return nextSubstrings[(int)currentDifficulty] = new()
                    {
                        substring = substringRawData.substring,
                        difficulty = substringRawData.difficulty,
                        answers = new(substringRawData.answers ?? new string[0])
                    };
                }
                catch (Exception e)
                {
                    Debug.LogWarning("Failed to load substring '" + substring + "': " + e.Message);
                }
            }
        }

        // Fallback so the game keeps running instead of throwing; the player can skip this one
        Debug.LogError("Could not load a substring; using fallback.");
        return new SubstringData { substring = "?", difficulty = (int)currentDifficulty, answers = new HashSet<string>() };
    }

    private IEnumerator LoadSubstringBundle()
    {

#if UNITY_WEBGL && !UNITY_EDITOR
        UnityWebRequest request = UnityWebRequestAssetBundle.GetAssetBundle(assetBundlePath);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError(request.error);
        }

        else
        {
            // Get downloaded asset bundle
            bundleRef = DownloadHandlerAssetBundle.GetContent(request);
        }
#else
      var assetBundleCreateRequest = AssetBundle.LoadFromFileAsync(assetBundlePath);
      yield return assetBundleCreateRequest;
      bundleRef = assetBundleCreateRequest.assetBundle;
#endif
    }

    //private IEnumerator UnzipBytes()
    //{
    //    string extractPath = Application.streamingAssetsPath;
    //    string filePath = Path.Combine(extractPath, "substrings");
    //    string zipFilePath = Path.Combine(extractPath, "substringsZIP.zip");

    //    if (!File.Exists(filePath))
    //    {
    //        UnityWebRequest request = UnityWebRequest.Get(zipFilePath);
    //        yield return request.SendWebRequest();

    //        if (request.result == UnityWebRequest.Result.Success)
    //        {

    //            ZipFile.ExtractToDirectory(zipFilePath, extractPath);
    //            Debug.Log("Extraction complete!");

    //        }

    //        else
    //        {
    //            Debug.LogError("Failed to check Zip files at: " + request.error);
    //        }
    //    }
    //}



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
