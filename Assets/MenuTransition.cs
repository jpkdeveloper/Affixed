using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuTransition : MonoBehaviour, IPointerClickHandler
{
    CanvasGroup group;
    private float fadeTime = 0.5f;


    private void OnValidate()
    {
        fadeTime = 0.5f;
        group = GetComponent<CanvasGroup>();
    }

    public void Transition(MenuTransition menu)
    {
        StartCoroutine(TransitionTo(menu));
    }

    private IEnumerator TransitionTo(MenuTransition menu)
    {
        group.blocksRaycasts = false;
        float progress = 0;

        while (progress < fadeTime)
        {
            group.alpha = Mathf.Lerp(1f, 0f, (progress / fadeTime));
            progress += Time.deltaTime;

            yield return null;
        }

        group.alpha = 0;

        StartCoroutine(menu.TransitionIn());
        yield break;
    }

    private IEnumerator TransitionIn()
    {
        float progress = 0;

        while (progress < fadeTime)
        {
            group.alpha = Mathf.Lerp(0f, 1f, (progress / fadeTime));
            progress += Time.deltaTime;

            yield return null;
        }

        group.alpha = 1;
        group.blocksRaycasts = true;
        yield break;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("HELLO");
    }
}

