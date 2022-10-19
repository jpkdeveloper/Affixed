using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameButtonEvent : ButtonEvent
{
    [SerializeField]
    protected GameModeSO modeTransition;

    public override void OnPointerClick(PointerEventData eventData)
    {

        MenuController.Instance.StartCoroutine(
            MenuController.Instance.Transition(MenuController.Instance.groupDict[currentGroup],
            MenuController.Instance.groupDict[transitionGroup],
            modeTransition));
    }
}
