using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameButtonEvent : ButtonEvent
{
    [SerializeField]
    protected Difficulty difficulty;


    public override void OnPointerClick(PointerEventData eventData)
    {

        MenuController.Instance.StartCoroutine(
            MenuController.Instance.Transition(currentGroup,
            transitionGroup,
            GameModeController.Instance.GetGameModeSO(difficulty)));
    }
}
