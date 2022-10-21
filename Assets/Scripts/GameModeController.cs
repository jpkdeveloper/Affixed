using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Newtonsoft.Json;
using System.IO;
using System;
using UnityEngine.Windows;
using UnityEngine.UI;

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


    public List<Image> ColorImages => colorImages;
    public List<TMP_Text> ColorText => colorText;

    private TouchScreenKeyboard keyboard;
    private bool isPlaying = false;
    private bool hasInput = false;

    private readonly int maxChars = 24;
    private readonly int maxScores = 6;

    private SubstringData substringData;

    private SaveData saveData;
    public SaveData SaveData
    {
        get { return saveData; }
        set { saveData = value; }
    }

    private int minAnswerCount = 150;
    private System.Random rng;
    List<SubstringData> substringDataList;

    Task substringTask;
    Task timerTask;
    Task transitionTask;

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

        //keyboard.active = true;

        int score = 0;
        int solved = 0;
        int skips = 0;

        float countDown = 4;
        while ((int)countDown > 0)
        {
            countDown -= Time.deltaTime;
            substringText.text = ((int)countDown).ToString();

            yield return null;
        }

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
                inputTextField.text.Remove(maxChars - 1, numChars - (maxChars - 1));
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

                    int numLetters = input.Length - 3;

                    score += numLetters;
                    scoreText.text = string.Format("Score: {0}", score.ToString());

                    solved++;
                    solvedText.text = string.Format("Solved: {0}", solved.ToString());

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

            //    EndMode();

            //    yield break;

            //}

            yield return null;
        }

        //Results Page updates
        difficultyResult.text = gameMode.ModeName;
        scoreResult.text = score.ToString();
        wordsResult.text = solved.ToString();
        skipsResult.text = skips.ToString();


        var scoreTuple = Tuple.Create(gameMode.ModeName, score, solved, skips);

        //Top Score Insert
        switch (gameMode.ID)
        {
            case 1:
                if (saveData.casualTopScore.Item2 < score)
                    saveData.casualTopScore = scoreTuple;
                break;
            case 2:
                if (saveData.normalTopScore.Item2 < score)
                    saveData.casualTopScore = scoreTuple;
                break;
            case 3:
                if (saveData.advanceTopScore.Item2 < score)
                    saveData.casualTopScore = scoreTuple;
                break;
        }

        //Previous Score Insert
        var length = maxScores;
        for (int i = (length - 2); i != -1; i--)
        {
            saveData.previousScores[i] = saveData.previousScores[i + 1];
        }

        saveData.previousScores[0] = scoreTuple;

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
        temp[0].text = (saveData.casualTopScore.Item1).ToString();
        temp[1].text = (saveData.casualTopScore.Item2).ToString();
        temp[2].text = (saveData.casualTopScore.Item3).ToString();
        temp[3].text = (saveData.casualTopScore.Item4).ToString();

        temp = normalTopScoreDisplay.GetComponentsInChildren<TMP_Text>();
        temp[0].text = (saveData.normalTopScore.Item1).ToString();
        temp[1].text = (saveData.normalTopScore.Item2).ToString();
        temp[2].text = (saveData.normalTopScore.Item3).ToString();
        temp[3].text = (saveData.normalTopScore.Item4).ToString();

        temp = advanceTopScoreDisplay.GetComponentsInChildren<TMP_Text>();
        temp[0].text = (saveData.advanceTopScore.Item1).ToString();
        temp[1].text = (saveData.advanceTopScore.Item2).ToString();
        temp[2].text = (saveData.advanceTopScore.Item3).ToString();
        temp[3].text = (saveData.advanceTopScore.Item4).ToString();

        int i = 0;
        foreach(GameObject GO in previousScoresDisplay)
        {
            var tempArr = GO.GetComponentsInChildren<TMP_Text>();

            tempArr[0].text = (saveData.previousScores[i].Item1).ToString();
            tempArr[1].text = (saveData.previousScores[i].Item2).ToString();
            tempArr[2].text = (saveData.previousScores[i].Item3).ToString();
            tempArr[3].text = (saveData.previousScores[i].Item4).ToString();

            i++;
        }
    }

}
