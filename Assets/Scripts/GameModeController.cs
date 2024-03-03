using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;
using System.Threading.Tasks;
using System.Linq;
using UnityEngine.InputSystem;


public class GameModeController : MonoBehaviour
{

    // "Global" instance
    public static GameModeController Instance;

    private readonly int MAX_CHARS = 16;
    private readonly int MAX_SCORES = 6;

    [Header("Substring Datafile")]
    [SerializeField] private SubstringStorage substrings;

    [Header("Game Modes")]
    [SerializeField] private GameModeSO casualGameMode;
    [SerializeField] private GameModeSO normalGameMode;
    [SerializeField] private GameModeSO advanceGameMode;

    [Header("Game Display Elements")]
    [SerializeField] private TMP_Text modeText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text substringText;
    [SerializeField] private TMP_Text solvedText;
    [SerializeField] private TMP_Text gameplayComments;
    [SerializeField] private TMP_InputField inputTextField;

    [Header("Colorable Elements")]
    [SerializeField] private List<Image> colorImages;
    [SerializeField] private List<TMP_Text> colorText;

    [Header("Game Results Data")]
    [SerializeField] private TMP_Text difficultyResult;
    [SerializeField] private TMP_Text scoreResult;
    [SerializeField] private TMP_Text wordsResult;
    [SerializeField] private TMP_Text skipsResult;
    [SerializeField] private GameObject scoredWordPrefab;
    [SerializeField] private GameObject scoredWordList;

    [Header("Saved Scores Data")]
    [SerializeField] private GameObject[] previousScoresDisplay;
    [SerializeField] private GameObject casualTopScoreDisplay;
    [SerializeField] private GameObject normalTopScoreDisplay;
    [SerializeField] private GameObject advanceTopScoreDisplay;

    public TMP_InputField InputTextField => inputTextField;
    public List<Image> ColorImages => colorImages;
    public List<TMP_Text> ColorText => colorText;

    TaskCoroutine timerTask;

    SubstringData currentSubstring;


    private bool isPlaying = false;

    private bool isSkiping = false;

    private bool hasInput = false;

    private bool isExiting = false;


    readonly string[] correctComments = new string[] { "Nice! ", "Great! ", "Awesome! ", "Amazing! ", "Cool! ", "Superb! ", "Terrific! " };
    readonly string[] incorrectComments = new string[] { "Incorrect!", "Try Again!", "Wrong!", "Invalid!" };
    readonly string[] skippedComments = new string[] { "Skipped!", "Another!", "Next Word!", "Try This One!" };

    int previousCorrectComment;
    int previousInccorectComment;
    int previousSkippedComment;
    readonly List<GameObject> scoredWords = new();

    private SaveLoadManager saveLoadManager => SaveLoadManager.Instance;

    private void Start()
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

        StartCoroutine(LoadGameThenStart());

    }

    public IEnumerator LoadGameThenStart()
    {
        saveLoadManager.LoadGame();
        UpdateScoresPage();
        SubstringStorage.Instance.StartLoadDifficulties();

        yield return new WaitForSeconds(2);

        StartCoroutine(MenuController.Instance.Transition(MenuController.Instance.LoadingGroup, MenuController.Instance.MainGroup));
    }

    public IEnumerator ModeStart(GameModeSO gameMode)
    {

        //Set default text values
        modeText.text = gameMode.ModeName;
        timeText.text = "Time: " + gameMode.MaxTime;
        scoreText.text = "Score: 0";
        solvedText.text = "Solved: 0";
        substringText.text = "...";
        inputTextField.text = "";
        gameplayComments.text = "Ready?";

        foreach (GameObject word in scoredWords)
        {
            Destroy(word);
        }

        scoredWords.Clear();

        //yield return new WaitUntil(() => loadSubstringsTask.IsCompleted);

        int score = 0;
        int words = 0;
        int skips = 0;

        gameplayComments.text = "Setting Up";
        substringText.text = "...";

        //Initial Substring
        yield return StartCoroutine(LoadNewSubstring());

        gameplayComments.text = "Get Ready!";
        float countDown = 4;
        while ((int)countDown > 0)
        {
            countDown -= Time.deltaTime;
            substringText.text = ((int)countDown).ToString();

            yield return null;
        }

        //Initial Substring
        yield return StartCoroutine(DisplayNewSubstring());

        //Set default bool values
        isPlaying = true;
        isSkiping = false;
        hasInput = false;
        isExiting = false;

        gameplayComments.text = "Go!";

        scoreText.text = string.Format("Score: {0}", score.ToString());
        HashSet<string> inputAnswers = new();

        //timerTask = new(GameTimer(gameMode.MaxTime));

        timerTask = new(GameTimer(10));

        while (timerTask.Running)
        {
            int numChars = inputTextField.text.Length;

            if (numChars > MAX_CHARS)
            {
                Debug.Log(numChars);
                inputTextField.text = inputTextField.text.Remove(MAX_CHARS);
            }

            if (isSkiping)
            {
                inputTextField.text = "";

                int index = UnityEngine.Random.Range(0, skippedComments.Length - 1);
                if (index == previousSkippedComment)
                {
                    if (index == 0)
                    {
                        index = UnityEngine.Random.Range(1, skippedComments.Length - 1);
                    }

                    else if (index == skippedComments.Length - 1)
                    {
                        index = UnityEngine.Random.Range(0, skippedComments.Length - 2);
                    }

                    else index++;
                }

                previousSkippedComment = index;

                gameplayComments.text = skippedComments[index];

                yield return StartCoroutine(LoadNewSubstring());
                yield return StartCoroutine(DisplayNewSubstring());

                isSkiping = false;
                skips++;
            }

            else if (hasInput)
            {
                Debug.Log("CURRENT STRING: " + inputTextField.text);
                string input = inputTextField.text;
                inputTextField.text = "";

                if (input.Length == 0)
                {
                    // continue
                }

                else if (currentSubstring.answers.Contains(input))
                {
                    inputAnswers.Add(input);

                    score += input.Length;
                    scoreText.text = string.Format("Score: {0}", score.ToString());

                    words++;
                    solvedText.text = string.Format("Solved: {0}", words.ToString());

                    int index = UnityEngine.Random.Range(0, correctComments.Length - 1);
                    if (index == previousCorrectComment)
                    {
                        if (index == 0)
                        {
                            index = UnityEngine.Random.Range(1, correctComments.Length - 1);
                        }

                        else if (index == correctComments.Length - 1)
                        {
                            index = UnityEngine.Random.Range(0, correctComments.Length - 2);
                        }

                        else index++;
                    }

                    previousCorrectComment = index;

                    gameplayComments.text = correctComments[index] + input.Length + " Points!";

                    //"<color=#0000ffff>"


                    var wordContainer = Instantiate(scoredWordPrefab, scoredWordList.transform);
                    scoredWords.Add(wordContainer);
                    var wordComponents = wordContainer.GetComponentsInChildren<TMP_Text>();

                    wordComponents[0].text = '#' + (scoredWords.Count).ToString() + '.';
                    wordComponents[1].richText = true;
                    wordComponents[1].text = input;
                    wordComponents[1].text = wordComponents[1].text.Replace(substringText.text, 
                                            "<color=blue>" + substringText.text + "</color>");



                    wordComponents[2].text = input.Length.ToString();

                    yield return StartCoroutine(LoadNewSubstring());
                    yield return StartCoroutine(DisplayNewSubstring());

                }

                else
                {
                    int index = UnityEngine.Random.Range(0, incorrectComments.Length - 1);
                    if (index == previousInccorectComment)
                    {
                        if (index == 0)
                        {
                            index = UnityEngine.Random.Range(1, incorrectComments.Length - 1);
                        }

                        else if (index == incorrectComments.Length - 1)
                        {
                            index = UnityEngine.Random.Range(0, incorrectComments.Length - 2);
                        }

                        else index++;
                    }

                    previousInccorectComment = index;

                    gameplayComments.text = incorrectComments[index];
                }

                hasInput = false;
            }

            //Player has exited the current game via escape, so terminate current game without saving score and return to the menu
            else if (isExiting)
            {
                if (timerTask.Running) timerTask.Stop();

                isPlaying = false;

                yield return StartCoroutine((MenuController.Instance.Transition(
                    MenuController.Instance.GameGroup,
                    MenuController.Instance.MainGroup)));

                yield break;

            }

            yield return null;
        }

        //Timer has ran out, save and display scores
        isPlaying = false;

        //Results Page updates
        difficultyResult.text = gameMode.ModeName;
        scoreResult.text = score.ToString();
        wordsResult.text = words.ToString();
        skipsResult.text = skips.ToString();

        ScoreTuple scoreTuple = new(gameMode.ModeName, score, words, skips);

        //Top Score Insert
        switch (gameMode.ID)
        {
            case 1:
                if (saveLoadManager.saveData.casualTopScore.score < score)
                    saveLoadManager.saveData.casualTopScore = scoreTuple;
                break;
            case 2:
                if (saveLoadManager.saveData.normalTopScore.score < score)
                    saveLoadManager.saveData.normalTopScore = scoreTuple;
                break;
            case 3:
                if (saveLoadManager.saveData.advanceTopScore.score < score)
                    saveLoadManager.saveData.advanceTopScore = scoreTuple;
                break;
        }

        Array.Copy(saveLoadManager.saveData.previousScores, 0, saveLoadManager.saveData.previousScores, 1, MAX_SCORES - 1);

        saveLoadManager.saveData.previousScores[0] = scoreTuple;

        saveLoadManager.Save();
        UpdateScoresPage();

        yield return StartCoroutine((MenuController.Instance.Transition(
            MenuController.Instance.GameGroup,
            MenuController.Instance.ResultGroup)));

        yield break;
    }

    public IEnumerator LoadNewSubstring()
    {
        yield return StartCoroutine(substrings.LoadNextSubstring(substrings =>
        {
            currentSubstring = substrings;
        }));
    }

    public IEnumerator DisplayNewSubstring()
    {

        float counter = 0;

        while (counter < 0.3f)
        {
            substringText.alpha = Mathf.Lerp(1f, 0f, (counter / 0.3f));

            counter += Time.deltaTime;

            yield return null;
        }

        substringText.text = currentSubstring.substring;
        counter = 0;
        yield return null;

        while (counter < 0.3f)
        {
            substringText.alpha = Mathf.Lerp(0f, 1f, (counter / 0.3f));

            counter += Time.deltaTime;

            yield return null;
        }

        Debug.LogFormat("Input words containing: '{0}'", currentSubstring.substring);
        Debug.LogFormat("Possible answers: '{0}'", currentSubstring.answers.Count);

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
        temp[1].text = (saveLoadManager.saveData.casualTopScore.score).ToString();
        temp[2].text = (saveLoadManager.saveData.casualTopScore.words).ToString();
        temp[3].text = (saveLoadManager.saveData.casualTopScore.skips).ToString();

        temp = normalTopScoreDisplay.GetComponentsInChildren<TMP_Text>();
        temp[0].text = "Normal";
        temp[1].text = (saveLoadManager.saveData.normalTopScore.score).ToString();
        temp[2].text = (saveLoadManager.saveData.normalTopScore.words).ToString();
        temp[3].text = (saveLoadManager.saveData.normalTopScore.skips).ToString();

        temp = advanceTopScoreDisplay.GetComponentsInChildren<TMP_Text>();
        temp[0].text = "Advance";
        temp[1].text = (saveLoadManager.saveData.advanceTopScore.score).ToString();
        temp[2].text = (saveLoadManager.saveData.advanceTopScore.words).ToString();
        temp[3].text = (saveLoadManager.saveData.advanceTopScore.skips).ToString();

        int i = 0;
        foreach (GameObject GO in previousScoresDisplay)
        {
            var tempArr = GO.GetComponentsInChildren<TMP_Text>();

            tempArr[0].text = (saveLoadManager.saveData.previousScores[i].mode).ToString();
            tempArr[1].text = (saveLoadManager.saveData.previousScores[i].score).ToString();
            tempArr[2].text = (saveLoadManager.saveData.previousScores[i].words).ToString();
            tempArr[3].text = (saveLoadManager.saveData.previousScores[i].skips).ToString();

            i++;
        }
    }

    public GameModeSO GetGameModeSO(Difficulty difficulty)
    {
        GameModeSO difficultyMode = difficulty switch
        {
            Difficulty.Easy => casualGameMode,
            Difficulty.Medium => normalGameMode,
            Difficulty.Hard => advanceGameMode,
            _ => throw new NotImplementedException(),
        };

        substrings.SetDifficulty(difficulty);

        return difficultyMode;
    }

    public void AlphaInput(string text)
    {
        if (isPlaying)
            inputTextField.text += text;
    }

    public void DeleteInput()
    {
        if (isPlaying && inputTextField.text.Length > 0)
        {
            inputTextField.text = inputTextField.text.Remove(inputTextField.text.Length - 1, 1);
        }
    }

    public void EnterInput()
    {
        if (isPlaying)
            hasInput = true;
    }
    public void SkipInput()
    {
        if (isPlaying)
            isSkiping = true;
    }

    public void ExitInput()
    {
        if (isPlaying)
            isExiting = true;
    }
}
