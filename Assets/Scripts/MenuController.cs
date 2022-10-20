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
    public Gradient DefaultGradient;
    public Image DefaultBackground;
    private Color currentColor;

    [SerializeField]
    float fadeInTime = 0.4f;

    [SerializeField]
    float fadeOutTime = 0.40f;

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

        currentColor = DefaultColorScheme;

    }

    public IEnumerator Transition(CanvasGroup currentGroup,
                                  CanvasGroup nextGroup,
                                  GameModeSO gameMode = null)
    {
        Color nextColor;

        if (gameMode == null)
        {
            nextColor = DefaultColorScheme;
        }

        else nextColor = gameMode.Color;


        float progress = 0;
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
        progress = 0;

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

        yield break;
    }
}

