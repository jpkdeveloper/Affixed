using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Newtonsoft.Json;
using System.IO;
using System;
using UnityEngine.Windows;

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

    [SerializeField] private TMP_Text modeText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text remainingSubstringText;
    [SerializeField] private TMP_Text displayedSubstringText;
    [SerializeField] private TMP_InputField inputTextField;

    private TouchScreenKeyboard keyboard;
    private bool isPlaying = false;
    private bool hasInput = false;

    private float timeRemaining;
    private int substringsRemaining;

    private SubstringData substringData;

    public bool HasInput
    {
        get { return hasInput; }
        set { hasInput = value; }
    }

    private int minAnswerCount = 150;
    private System.Random rng;
    List<SubstringData> substringDataList;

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

    public void InitMode(GameModeSO gameMode)
    {
        substringsRemaining = gameMode.MaxStrings;
        timeRemaining = gameMode.MaxTime;
        timeText.text = "Time: " + timeRemaining;
        modeText.text = gameMode.ModeName;
        scoreText.text = "Score: 0";
        remainingSubstringText.text = "To Go: " + substringsRemaining;
        displayedSubstringText.text = "_";
        inputTextField.text = "";
    }

    public IEnumerator ModeStart()
    {
        //keyboard.active = true;

        isPlaying = true;
        int score = 0;

        float countDown = 4;
        while ((int)countDown > 0)
        {
            countDown -= Time.deltaTime;
            displayedSubstringText.text = ((int)countDown).ToString();

            yield return null;
        }


        substringData = substringDataList[rng.Next(substringDataList.Count)];
        StartCoroutine(WordTransition());


        Debug.LogFormat("Input words containing: '{0}'", substringData.Substring);
        Debug.LogFormat("Possible answers: '{0}'", substringData.AnswerCount);
        scoreText.text = string.Format("Score: {0}", score.ToString());
        HashSet<string> inputAnswers = new();


        //write most of the game mode in this while loop
        while (timeRemaining > 0 || substringsRemaining > 0)
        {
            inputTextField.ActivateInputField();
            if (hasInput)
            {
                hasInput = false;

                string input = inputTextField.text;
                inputTextField.text = "";

                if (input.Length == 0)
                {
                    continue;
                }

                if (inputAnswers.Contains(input))
                {
                    Debug.Log("DUPLICATE");
                }
                else if (substringData.Answers.Contains(input))
                {
                    Debug.Log("YES");
                    inputAnswers.Add(input);
                    score++;
                    scoreText.text = string.Format("Score: {0}", score.ToString());

                    substringData = substringDataList[rng.Next(substringDataList.Count)];
                    StartCoroutine(WordTransition());
                }
                else
                {
                    Debug.Log("NO");
                }
            }

            timeRemaining -= Time.deltaTime;

            //use string builder here
            timeText.text = "Time: " + ((int)timeRemaining).ToString();
            yield return null;
        }

        Debug.LogFormat("Correct answers: {0}", inputAnswers.Count);

        ExitMode();
        yield break;
    }

    public void ExitMode()
    {
        StopAllCoroutines();
        //keyboard.active = false;
        isPlaying = false;
    }

    public IEnumerator WordTransition()
    {

        float counter = 0;

        while (counter < 0.3f)
        {
            displayedSubstringText.alpha = Mathf.Lerp(1f, 0f, (counter / 0.3f));

            counter += Time.deltaTime;

            yield return null;
        }

        displayedSubstringText.text = substringData.Substring;

        counter = 0;

        while (counter < 0.3f)
        {
            displayedSubstringText.alpha = Mathf.Lerp(0f, 1f, (counter / 0.3f));

            counter += Time.deltaTime;

            yield return null;
        }
    }

}
