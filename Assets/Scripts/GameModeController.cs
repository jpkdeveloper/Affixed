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
    [SerializeField] private TMP_Text remainingText;
    [SerializeField] private TMP_Text substringText;
    [SerializeField] private TMP_InputField inputTextField;

    private TouchScreenKeyboard keyboard;
    private bool isPlaying = false;
    public bool hasInput = false;

    private string inputString;

    private float timeRemaining;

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
        timeRemaining = gameMode.MaxTime;
        timeText.text = "Time: " + timeRemaining;
        modeText.text = gameMode.ModeName;
        scoreText.text = "Score: 0";
        remainingText.text = "To Go: 0";
        substringText.text = "_";
        inputTextField.text = "Click Here";
        inputString = "";
    }

    public IEnumerator ModeStart()
    {
        //keyboard.active = true;

        isPlaying = true;
        float countDown = 4;

        SubstringData substringData = substringDataList[rng.Next(substringDataList.Count)];

        Debug.LogFormat("Input words containing: '{0}'", substringData.Substring);
        Debug.LogFormat("Possible answers: '{0}'", substringData.AnswerCount);

        HashSet<string> inputAnswers = new();
        int score = 0;

        //count down before mode starts
        while ((int)countDown > 0)
        {
            countDown -= Time.deltaTime;
            substringText.text = ((int)countDown).ToString();

            yield return null;
        }

        //inputTextField.ActivateInputField();
        substringText.text = substringData.Substring;
        scoreText.text = string.Format("Score: {0}", score.ToString());

        //write most of the game mode in this while loop
        while (timeRemaining > 0)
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
                }
                else
                {
                    Debug.Log("NO");
                }
            }

            timeRemaining -= Time.deltaTime;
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

    public void InputEvent()
    {
        hasInput = true;
        Debug.Log("EVENT CHECK");
    }

}
