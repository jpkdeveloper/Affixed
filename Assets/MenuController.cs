using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class MenuController : MonoBehaviour
{

    // "Global" instance
    public static MenuController Instance;
    public Color DefaultColorScheme;
    public Image DefaultBackground;

    [Serializable]
    public class GroupComposition
    {
        public CanvasGroup CanvasGroup;
        public Image[] Images;
    }

    private Color currentColor;

    [SerializeField]
    float fadeInTime = 0.4f;

    [SerializeField]
    float fadeOutTime = 0.40f;

    [SerializeField]
    private List<GroupComposition> groupComps;

    public Dictionary<CanvasGroup, GroupComposition> groupDict = new();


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

    private void Start()
    {
        foreach(GroupComposition group in groupComps)
        {
            groupDict.Add(group.CanvasGroup, group);
        }
    }

    public IEnumerator Transition(GroupComposition currentGroup,
                                  GroupComposition nextGroup,
                                  GameModeSO gameModeTransition = null)
    {
        Color nextColor;

        if (gameModeTransition == null)
        {
            nextColor = DefaultColorScheme;
        }

        else nextColor = gameModeTransition.Color;


        float progress = 0;
        currentGroup.CanvasGroup.blocksRaycasts = false;

        while (progress < fadeOutTime)
        {
            currentGroup.CanvasGroup.alpha = Mathf.Lerp(1f, 0f, (progress / fadeOutTime));

            progress += Time.deltaTime;

            yield return null;
        }

        foreach (Image image in currentGroup.Images)
        {
            image.color = DefaultColorScheme;
        }

        currentGroup.CanvasGroup.alpha = 0;
        progress = 0;

        if (gameModeTransition != null)
        {
            GameModeController.Instance.InitMode(gameModeTransition);
            GameModeController.Instance.StartCoroutine(GameModeController.Instance.ModeStart());
        }

        while (progress < fadeInTime)
        {

            foreach (Image image in nextGroup.Images)
            {
                image.color = Color.Lerp(currentColor, nextColor, (progress / fadeInTime));
            }

            DefaultBackground.color = Color.Lerp(currentColor, nextColor, (progress / fadeInTime));
            nextGroup.CanvasGroup.alpha = Mathf.Lerp(0f, 1f, (progress / fadeInTime));
            progress += Time.deltaTime;

            yield return null;
        }

        foreach (Image image in nextGroup.Images)
        {
            image.color = nextColor;
        }

        DefaultBackground.color = nextColor;
        currentColor = nextColor;
        nextGroup.CanvasGroup.alpha = 1;
        nextGroup.CanvasGroup.blocksRaycasts = true;

        yield break;
    }
}

