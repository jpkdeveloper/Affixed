using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardKeys : MonoBehaviour
{
    GameModeController gameModeController;
    TMP_InputField inputTextField;

    [Header("Keyboard Input Controller")]
    private KeyboardInput keyboardInput;

    private Dictionary<InputAction, string> alphaDict;

    private void Start()
    {
        gameModeController = GameModeController.Instance;
        inputTextField = gameModeController.InputTextField;

        keyboardInput = new();

        //Keyboard Event Assignment
        keyboardInput.Map.Key_Q.performed += AlphaInput;
        keyboardInput.Map.Key_W.performed += AlphaInput;
        keyboardInput.Map.Key_E.performed += AlphaInput;
        keyboardInput.Map.Key_R.performed += AlphaInput;
        keyboardInput.Map.Key_T.performed += AlphaInput;
        keyboardInput.Map.Key_Y.performed += AlphaInput;
        keyboardInput.Map.Key_U.performed += AlphaInput;
        keyboardInput.Map.Key_I.performed += AlphaInput;
        keyboardInput.Map.Key_O.performed += AlphaInput;
        keyboardInput.Map.Key_P.performed += AlphaInput;
        keyboardInput.Map.Key_A.performed += AlphaInput;
        keyboardInput.Map.Key_S.performed += AlphaInput;
        keyboardInput.Map.Key_D.performed += AlphaInput;
        keyboardInput.Map.Key_F.performed += AlphaInput;
        keyboardInput.Map.Key_G.performed += AlphaInput;
        keyboardInput.Map.Key_H.performed += AlphaInput;
        keyboardInput.Map.Key_J.performed += AlphaInput;
        keyboardInput.Map.Key_K.performed += AlphaInput;
        keyboardInput.Map.Key_L.performed += AlphaInput;
        keyboardInput.Map.Key_Z.performed += AlphaInput;
        keyboardInput.Map.Key_X.performed += AlphaInput;
        keyboardInput.Map.Key_C.performed += AlphaInput;
        keyboardInput.Map.Key_V.performed += AlphaInput;
        keyboardInput.Map.Key_B.performed += AlphaInput;
        keyboardInput.Map.Key_N.performed += AlphaInput;
        keyboardInput.Map.Key_M.performed += AlphaInput;

        alphaDict = new Dictionary<InputAction, string>
        {
            [keyboardInput.Map.Key_Q] = "q",
            [keyboardInput.Map.Key_W] = "w",
            [keyboardInput.Map.Key_E] = "e",
            [keyboardInput.Map.Key_R] = "r",
            [keyboardInput.Map.Key_T] = "t",
            [keyboardInput.Map.Key_Y] = "y",
            [keyboardInput.Map.Key_U] = "u",
            [keyboardInput.Map.Key_I] = "i",
            [keyboardInput.Map.Key_O] = "o",
            [keyboardInput.Map.Key_P] = "p",
            [keyboardInput.Map.Key_A] = "a",
            [keyboardInput.Map.Key_S] = "s",
            [keyboardInput.Map.Key_D] = "d",
            [keyboardInput.Map.Key_F] = "f",
            [keyboardInput.Map.Key_G] = "g",
            [keyboardInput.Map.Key_H] = "h",
            [keyboardInput.Map.Key_J] = "j",
            [keyboardInput.Map.Key_K] = "k",
            [keyboardInput.Map.Key_L] = "l",
            [keyboardInput.Map.Key_Z] = "z",
            [keyboardInput.Map.Key_X] = "x",
            [keyboardInput.Map.Key_C] = "c",
            [keyboardInput.Map.Key_V] = "v",
            [keyboardInput.Map.Key_B] = "b",
            [keyboardInput.Map.Key_N] = "n",
            [keyboardInput.Map.Key_M] = "m",
        };

        keyboardInput.Map.Key_Backspace.performed += BackspaceInput;
        keyboardInput.Map.Key_Enter.performed += EnterInput;
        keyboardInput.Map.Key_Esc.performed += EscapeInput;
        keyboardInput.Map.Key_Space.performed += SpaceInput;

        keyboardInput.Enable();
    }
    private void AlphaInput(InputAction.CallbackContext ctx)
    {
        Debug.Log("KEY PRESSED: " + alphaDict[ctx.action]);

        if (gameModeController.IsPlaying)
            inputTextField.text += alphaDict[ctx.action];
    }

    private void BackspaceInput(InputAction.CallbackContext ctx)
    {
        if (gameModeController.IsPlaying && inputTextField.text.Length > 0)
        {
            inputTextField.text = inputTextField.text.Remove(inputTextField.text.Length - 1, 1);
        }
    }

    private void EnterInput(InputAction.CallbackContext ctx)
    {
        if (gameModeController.IsPlaying)
            gameModeController.EnterInput();
    }
    private void SpaceInput(InputAction.CallbackContext ctx)
    {
        if (gameModeController.IsPlaying)
            gameModeController.SkipSubstring();
    }

    private void EscapeInput(InputAction.CallbackContext ctx)
    {
        if (gameModeController.IsPlaying)
            gameModeController.ExitMode();
    }
}
