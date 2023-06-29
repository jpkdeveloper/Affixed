using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OnScreenKey : MonoBehaviour
{
    GameModeController gameModeController;
    TMP_InputField inputTextField;

    private void Start()
    {
        gameModeController = GameModeController.Instance;
        inputTextField = gameModeController.InputTextField;
    }

    public void KeyInput(string keyValue)
    {
        if(gameModeController.IsPlaying)
            inputTextField.text += keyValue;
    }

    public void BackspaceInput()
    {
        if (gameModeController.IsPlaying && inputTextField.text.Length > 0)
        {
            Debug.Log("CHECK");
            inputTextField.text = inputTextField.text.Remove(inputTextField.text.Length - 1, 1);
        }
    }
}
