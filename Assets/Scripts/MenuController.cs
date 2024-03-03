using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class MenuController : MonoBehaviour
{

    // "Global" instance
    public static MenuController Instance;

    public Color DefaultColorScheme;
    public Image DefaultBackground;

    private Color currentColor;
    private CanvasGroup activeGroup;

    [SerializeField] KeyCode escapeButton;

    [SerializeField]
    float fadeInTime = 0.4f;

    [SerializeField]
    float fadeOutTime = 0.40f;

    [Header("Primary Groups")]
    [SerializeField] CanvasGroup loadingGroup;
    [SerializeField] CanvasGroup mainGroup;
    [SerializeField] CanvasGroup gameGroup;
    [SerializeField] CanvasGroup exitGroup;
    [SerializeField] CanvasGroup resultGroup;

    public CanvasGroup LoadingGroup => loadingGroup;
    public CanvasGroup MainGroup => mainGroup;
    public CanvasGroup GameGroup => gameGroup;
    public CanvasGroup ExitGroup => exitGroup;
    public CanvasGroup ResultGroup => resultGroup;
    public CanvasGroup ActiveGroup => activeGroup;

    bool isTransitioning = false;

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

        activeGroup = mainGroup;
        currentColor = DefaultColorScheme;

    }

    private void Update()
    {
        if (Input.GetKeyDown(escapeButton))
        {
            if (activeGroup != mainGroup && activeGroup != exitGroup)
            {
                if (activeGroup != gameGroup)
                {
                    StartCoroutine(Transition(activeGroup, mainGroup));
                }

                else
                {
                    GameModeController.Instance.ExitInput();
                }
            }

            else if (activeGroup == mainGroup)
            {
                StartCoroutine(Transition(mainGroup, exitGroup));
            }

            else
            {
                ExitButton();
            }
        }
    }

    public IEnumerator Transition(CanvasGroup currentGroup,
                                  CanvasGroup nextGroup,
                                  GameModeSO gameMode = null)
    {
        if (isTransitioning)
        {
            yield break;
        }

        isTransitioning = true;
        float progress;
        Color nextColor = DefaultColorScheme;

        if (currentGroup != null)
        {

            if (gameMode != null)
            {
                nextColor = gameMode.Color;
            }

            progress = 0;
            currentGroup.blocksRaycasts = false;

            while (progress < fadeOutTime)
            {
                currentGroup.alpha = Mathf.Lerp(1f, 0f, (progress / fadeOutTime));

                progress += Time.deltaTime;

                yield return null;
            }

            if (gameMode != null)
            {
                foreach (Image image in GameModeController.Instance.ColorImages)
                {
                    image.color = gameMode.Color;
                }

                foreach (TMP_Text text in GameModeController.Instance.ColorText)
                {
                    text.color = gameMode.Color;
                    text.gameObject.GetComponent<WordWobble>().Gradient = gameMode.Gradient;
                }

                GameModeController.Instance.StartCoroutine(GameModeController.Instance.ModeStart(gameMode));
            }

            currentGroup.alpha = 0;
            currentGroup.gameObject.SetActive(false);
        }

        progress = 0;
        nextGroup.gameObject.SetActive(true);

        while (progress < fadeInTime)
        {

            DefaultBackground.color = Color.Lerp(currentColor, nextColor, (progress / fadeInTime));
            nextGroup.alpha = Mathf.Lerp(0f, 1f, (progress / fadeInTime));
            progress += Time.deltaTime;

            yield return null;
        }

        DefaultBackground.color = nextColor;
        currentColor = nextColor;
        nextGroup.alpha = 1;
        nextGroup.blocksRaycasts = true;

        activeGroup = nextGroup;
        isTransitioning = false;
        yield break;
    }

    public void ExitButton()
    {
        Application.Quit();
    }
}

