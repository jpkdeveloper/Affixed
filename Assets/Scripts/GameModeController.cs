using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Newtonsoft.Json;
using System.IO;
using System;
using UnityEngine.Windows;
using UnityEngine.UI;
using System.Numerics;

public class SubstringData
{
    public string Substring { get; set; }
    public int AnswerCount { get; set; }
    public List<string> Answers { get; set; }
}

public class GameModeController : MonoBehaviour
{
    // "Global" instance
    public static GameModeController Instance;

    [Header("Transitional Data")]
    [SerializeField] private CanvasGroup gameGroup;
    [SerializeField] private CanvasGroup resultGroup;
    [SerializeField] private ExitModeButton exitButton;

    [Header("Game Display Elements")]
    [SerializeField] private TMP_Text modeText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text substringText;
    [SerializeField] private TMP_Text solvedText;
    [SerializeField] private TMP_Text scoreEarnedText;
    [SerializeField] private TMP_InputField inputTextField;

    [Header("Colorable Elements")]
    [SerializeField] private List<Image> colorImages;
    [SerializeField] private List<TMP_Text> colorText;

    [Header("Game Results Data")]
    [SerializeField] private TMP_Text difficultyResult;
    [SerializeField] private TMP_Text scoreResult;
    [SerializeField] private TMP_Text wordsResult;
    [SerializeField] private TMP_Text skipsResult;

    [Header("Saved Scores Data")]
    [SerializeField] private GameObject[] previousScoresDisplay;
    [SerializeField] private GameObject casualTopScoreDisplay;
    [SerializeField] private GameObject normalTopScoreDisplay;
    [SerializeField] private GameObject advanceTopScoreDisplay;

    public BigInteger bigInt = 1;
    public int BigInt
    {
        get { return (int)bigInt; }
        set { bigInt = value; }
    }


    public List<Image> ColorImages => colorImages;
    public List<TMP_Text> ColorText => colorText;

    private TouchScreenKeyboard keyboard;
    private bool isPlaying = false;

    private readonly int maxChars = 24;
    private readonly int maxScores = 6;

    private SubstringData substringData;

    private int minAnswerCount = 150;
    private System.Random rng;
    List<SubstringData> substringDataList;

    Task substringTask;
    Task timerTask;
    Task transitionTask;

    private bool hasInput = false;
    public bool HasInput
    {
        get { return hasInput; }
        set { hasInput = value; }
    }

    string[] comments = new string[] {"Nice! ","Great! ","Awesome! ","Amazing! ","Cool! ","Superb! ","Terrific! "};

    private void Awake()
    {
        //keyboard = TouchScreenKeyboard.Open(inputText.text, TouchScreenKeyboardType.Default, false, false, false, false);
        //keyboard.active = false;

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

        SaveLoadManager.LoadGame();
        UpdateScoresPage();

        rng = new();
        string jsonString = System.IO.File.ReadAllText("SubstringData/substrings_3.json");
        substringDataList = JsonConvert.DeserializeObject<List<SubstringData>>(jsonString);

        for (int i = 0; i<substringDataList.Count; ++i)
        {
            if (substringDataList[i].AnswerCount < minAnswerCount)
            {
                substringDataList.RemoveRange(i, substringDataList.Count - i);
                break;
            }
        }
    }

    public IEnumerator ModeStart(GameModeSO gameMode)
    {
        isPlaying = true;

        modeText.text = gameMode.ModeName;
        timeText.text = "Time: " + gameMode.MaxTime;
        scoreText.text = "Score: 0";
        solvedText.text = "Solved: 0";
        substringText.text = "";
        inputTextField.text = "";
        scoreEarnedText.text = "Ready?";

        //keyboard.active = true;

        int score = 0;
        int words = 0;
        int skips = 0;

        float countDown = 4;
        while ((int)countDown > 0)
        {
            countDown -= Time.deltaTime;
            substringText.text = ((int)countDown).ToString();

            yield return null;
        }

        scoreEarnedText.text = "Go!";

        //exitButton.Refresh();

        substringTask = new(NewSubstring());
        while(substringTask.Running) { yield return null; }

        Debug.LogFormat("Input words containing: '{0}'", substringData.Substring);
        Debug.LogFormat("Possible answers: '{0}'", substringData.AnswerCount);
        scoreText.text = string.Format("Score: {0}", score.ToString());
        HashSet<string> inputAnswers = new();

        timerTask = new(GameTimer(gameMode.MaxTime));

        while (timerTask.Running)
        {
            int numChars = inputTextField.textComponent.textInfo.characterCount;
            inputTextField.ActivateInputField();

            if (numChars > maxChars)
            {
                //buggy
                //inputTextField.text.Remove(maxChars - 1, numChars - (maxChars - 1));
            }

            if (hasInput)
            {
                hasInput = false;

                string input = inputTextField.text;
                inputTextField.text = "";

                if (input.Length == 0)
                {
                    continue;
                }

                else if (input.Contains("?"))
                {
                    substringTask = new(NewSubstring());
                    skips++;
                }

                else if (inputAnswers.Contains(input))
                {
                    Debug.Log("DUPLICATE");
                }

                else if (substringData.Answers.Contains(input))
                {
                    Debug.Log("YES");
                    inputAnswers.Add(input);

                    score += input.Length;
                    scoreText.text = string.Format("Score: {0}", score.ToString());

                    words++;
                    solvedText.text = string.Format("Solved: {0}", words.ToString());

                    scoreEarnedText.text = comments[UnityEngine.Random.Range(0, comments.Length - 1)] + input.Length + " Points!";

                    substringTask = new(NewSubstring());
                    while (substringTask.Running) { yield return null; }

                }

                else
                {
                    Debug.Log("NO");
                }
            }

            //if(exitButton.IsExiting)
            //{

            //    transitionTask = new(MenuController.Instance.Transition(
            //    gameGroup,
            //    exitButton.TransitionGroup));
            //    while (transitionTask.Running) { yield return null; }

            //    inputTextField.DeactivateInputField();
            //    EndMode();

            //    yield break;

            //}

            yield return null;
        }

        inputTextField.DeactivateInputField();

        //Results Page updates
        difficultyResult.text = gameMode.ModeName;
        scoreResult.text = score.ToString();
        wordsResult.text = words.ToString();
        skipsResult.text = skips.ToString();


        ScoreTuple scoreTuple = new(gameMode.ModeName, score, words, skips);
        //scoreTuple.mode = gameMode.ModeName;
        //scoreTuple.score = score;
        //scoreTuple.words = words;
        //scoreTuple.skips = skips;

        //Top Score Insert
        switch (gameMode.ID)
        {
            case 1:
                if (SaveLoadManager.saveData.casualTopScore.score < score)
                    SaveLoadManager.saveData.casualTopScore = scoreTuple;
                break;
            case 2:
                if (SaveLoadManager.saveData.normalTopScore.score < score)
                    SaveLoadManager.saveData.normalTopScore = scoreTuple;
                break;
            case 3:
                if (SaveLoadManager.saveData.advanceTopScore.score < score)
                    SaveLoadManager.saveData.advanceTopScore = scoreTuple;
                break;
        }

        //Debug.Log(SaveLoadManager.saveData.previousScores.Length);

        //Previous Score Insert
        //for (int i = (maxScores - 2); i != -1; i--)
        //{
        //    SaveLoadManager.saveData.previousScores[i+1] = SaveLoadManager.saveData.previousScores[i];
        //}

        Array.Copy(SaveLoadManager.saveData.previousScores, 0, SaveLoadManager.saveData.previousScores, 1, maxScores - 1);

        SaveLoadManager.saveData.previousScores[0] = scoreTuple;

        SaveLoadManager.Save();
        UpdateScoresPage();

        transitionTask = new(MenuController.Instance.Transition(
            gameGroup,
            resultGroup));

        while (transitionTask.Running) { yield return null; }

        EndMode();
        yield break;
    }

    public void EndMode()
    {
        StopAllCoroutines();
        if(timerTask.Running)       timerTask.Stop();
        if(substringTask.Running)   substringTask.Stop();
        if(transitionTask.Running)  transitionTask.Stop();

        //keyboard.active = false;;
        isPlaying = false;
    }

    public IEnumerator NewSubstring()
    {
        substringData = substringDataList[rng.Next(substringDataList.Count)];

        float counter = 0;

        while (counter < 0.3f)
        {
            substringText.alpha = Mathf.Lerp(1f, 0f, (counter / 0.3f));

            counter += Time.deltaTime;

            yield return null;
        }

        substringText.text = substringData.Substring;

        counter = 0;

        while (counter < 0.3f)
        {
            substringText.alpha = Mathf.Lerp(0f, 1f, (counter / 0.3f));

            counter += Time.deltaTime;

            yield return null;
        }

        yield break;
    }

    public IEnumerator GameTimer(float time)
    {
        while (time > 0)
        {
            time -= Time.deltaTime;

            //use string builder here
            timeText.text = "Time: " + ((int)time).ToString();

            yield return null;
        }

        yield break;
    }

    public void UpdateScoresPage()
    {
        var temp = casualTopScoreDisplay.GetComponentsInChildren<TMP_Text>();
        temp[0].text = "Casual";
        temp[1].text = (SaveLoadManager.saveData.casualTopScore.score).ToString();
        temp[2].text = (SaveLoadManager.saveData.casualTopScore.words).ToString();
        temp[3].text = (SaveLoadManager.saveData.casualTopScore.skips).ToString();

        temp = normalTopScoreDisplay.GetComponentsInChildren<TMP_Text>();
        temp[0].text = "Normal";
        temp[1].text = (SaveLoadManager.saveData.normalTopScore.score).ToString();
        temp[2].text = (SaveLoadManager.saveData.normalTopScore.words).ToString();
        temp[3].text = (SaveLoadManager.saveData.normalTopScore.skips).ToString();

        temp = advanceTopScoreDisplay.GetComponentsInChildren<TMP_Text>();
        temp[0].text = "Advance";
        temp[1].text = (SaveLoadManager.saveData.advanceTopScore.score).ToString();
        temp[2].text = (SaveLoadManager.saveData.advanceTopScore.words).ToString();
        temp[3].text = (SaveLoadManager.saveData.advanceTopScore.skips).ToString();

        int i = 0;
        foreach(GameObject GO in previousScoresDisplay)
        {
            var tempArr = GO.GetComponentsInChildren<TMP_Text>();

            tempArr[0].text = (SaveLoadManager.saveData.previousScores[i].mode).ToString();
            tempArr[1].text = (SaveLoadManager.saveData.previousScores[i].score).ToString();
            tempArr[2].text = (SaveLoadManager.saveData.previousScores[i].words).ToString();
            tempArr[3].text = (SaveLoadManager.saveData.previousScores[i].skips).ToString();

            i++;
        }
    }

}
