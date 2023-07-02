using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OnScreenKey : MonoBehaviour
{
    GameModeController gameModeController;

    private void Start()
    {
        gameModeController = GameModeController.Instance;
    }

    public void AlphaKeyInput(string keyValue) => gameModeController.AlphaInput(keyValue);
    public void BackspaceKeyInput() => gameModeController.DeleteInput();
    public void EnterKeyInput() => gameModeController.EnterInput();
}
