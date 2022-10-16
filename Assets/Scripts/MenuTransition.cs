using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuTransition : MonoBehaviour
{
    CanvasGroup group;
    float fadeInTime = 0.35f;
    float fadeOutTime = 0.35f;


    private void OnValidate()
    {
           fadeInTime = 0.35f;
           fadeOutTime = 0.35f;
           group = GetComponent<CanvasGroup>();
    }

    public void TransitionTo(MenuTransition menu)
    {
        StartCoroutine(TransitionOut(menu));
    }

    private IEnumerator TransitionOut(MenuTransition menu)
    {
        group.blocksRaycasts = false;
        float progress = 0;

        while (progress < fadeOutTime)
        {
            group.alpha = Mathf.Lerp(1f, 0f, (progress / fadeOutTime));
            progress += Time.deltaTime;

            yield return null;
        }

        group.alpha = 0;

        yield return StartCoroutine(menu.TransitionIn());
    }

    private IEnumerator TransitionIn()
    {
        float progress = 0;

        while (progress < fadeInTime)
        {
            group.alpha = Mathf.Lerp(0f, 1f, (progress / fadeInTime));
            progress += Time.deltaTime;

            yield return null;
        }

        group.alpha = 1;
        group.blocksRaycasts = true;
        yield break;
    }
}

