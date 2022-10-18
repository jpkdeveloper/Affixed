using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class ButtonEvent : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private CanvasGroup currentGroup;

    [SerializeField]
    private CanvasGroup transitionGroup;

    [Header("Optional")]
    [SerializeField]
    private GameModeSO modeTransition;


    public void OnPointerClick(PointerEventData eventData)
    {

        MenuController.Instance.StartCoroutine(
            MenuController.Instance.Transition(MenuController.Instance.groupDict[currentGroup],
            MenuController.Instance.groupDict[transitionGroup],
            modeTransition));
    }
}
