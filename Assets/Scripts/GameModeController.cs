using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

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

        //count down before mode starts
        while((int)countDown > 0)
        {
            countDown -= Time.deltaTime;
            substringText.text = ((int)countDown).ToString();

            yield return null;
        }

        //write most of the game mode in this while loop
        while(timeRemaining > 0)
        {

            if(hasInput)
            {
                //compare substring entries to player input
                hasInput = false;
            }

            timeRemaining -= Time.deltaTime;
            timeText.text = "Time: " + ((int)timeRemaining).ToString();
            yield return null;
        }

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
