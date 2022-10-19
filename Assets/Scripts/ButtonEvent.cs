using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class ButtonEvent : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    protected CanvasGroup currentGroup;

    [SerializeField]
    protected CanvasGroup transitionGroup;

    public CanvasGroup CurrentGroup => currentGroup;
    public CanvasGroup TransitionGroup => transitionGroup;

    public virtual void OnPointerClick(PointerEventData eventData)
    {

        MenuController.Instance.StartCoroutine(
            MenuController.Instance.Transition(MenuController.Instance.groupDict[currentGroup],
            MenuController.Instance.groupDict[transitionGroup]));
    }
}
