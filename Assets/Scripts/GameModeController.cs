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
    [SerializeField] private GameObject[] previousScoresArray;
    [SerializeField] private TMP_Text casualTopScore;
    [SerializeField] private TMP_Text normalTopScore;
    [SerializeField] private TMP_Text advanceTopScore;


    public List<Image> ColorImages => colorImages;
    public List<TMP_Text> ColorText => colorText;

    private TouchScreenKeyboard keyboard;
    private bool isPlaying = false;
    private bool hasInput = false;

    private readonly int maxChars = 24;

    private SubstringData substringData;

    public bool HasInput
    {
        get { return hasInput; }
        set { hasInput = value; }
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

        print("debug");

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
        int numSolved = 0;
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

                    numSolved++;
                    solvedText.text = string.Format("Solved: {0}", numSolved.ToString());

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

        difficultyResult.text = gameMode.ModeName;
        scoreResult.text = score.ToString();
        wordsResult.text = numSolved.ToString();
        skipsResult.text = skips.ToString();

        //Top Score Insert
        int tempInt;
        switch (gameMode.ID)
        {
            case 1:
                int.TryParse(casualTopScore.text, out tempInt);
                if (tempInt < score)
                casualTopScore.text = score.ToString();
                break;
            case 2:
                int.TryParse(casualTopScore.text, out tempInt);
                if (tempInt < score)
                    normalTopScore.text = score.ToString();
                break;
            case 3:
                int.TryParse(casualTopScore.text, out tempInt);
                if (tempInt < score)
                    advanceTopScore.text = score.ToString();
                break;
        }

        //Previous Score Insert
        var length = previousScoresArray.Length;
        for (int i = (length - 2); i != -1; i--)
        {
            Debug.Log("Hello" + i);
            var arr1 = previousScoresArray[i].GetComponentsInChildren<TMP_Text>();
            var arr2 = previousScoresArray[i+1].GetComponentsInChildren<TMP_Text>();
            arr2[0].text = new(arr1[0].text);
            arr2[1].text = new(arr1[1].text);
        }
        var newScoreInsert = previousScoresArray[0].GetComponentsInChildren<TMP_Text>();
        newScoreInsert[0].text = gameMode.ModeName;
        newScoreInsert[1].text = score.ToString();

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

}
