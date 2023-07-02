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
        keyboardInput.Map.Key_Q.performed += AlphaKeyInput;
        keyboardInput.Map.Key_W.performed += AlphaKeyInput;
        keyboardInput.Map.Key_E.performed += AlphaKeyInput;
        keyboardInput.Map.Key_R.performed += AlphaKeyInput;
        keyboardInput.Map.Key_T.performed += AlphaKeyInput;
        keyboardInput.Map.Key_Y.performed += AlphaKeyInput;
        keyboardInput.Map.Key_U.performed += AlphaKeyInput;
        keyboardInput.Map.Key_I.performed += AlphaKeyInput;
        keyboardInput.Map.Key_O.performed += AlphaKeyInput;
        keyboardInput.Map.Key_P.performed += AlphaKeyInput;
        keyboardInput.Map.Key_A.performed += AlphaKeyInput;
        keyboardInput.Map.Key_S.performed += AlphaKeyInput;
        keyboardInput.Map.Key_D.performed += AlphaKeyInput;
        keyboardInput.Map.Key_F.performed += AlphaKeyInput;
        keyboardInput.Map.Key_G.performed += AlphaKeyInput;
        keyboardInput.Map.Key_H.performed += AlphaKeyInput;
        keyboardInput.Map.Key_J.performed += AlphaKeyInput;
        keyboardInput.Map.Key_K.performed += AlphaKeyInput;
        keyboardInput.Map.Key_L.performed += AlphaKeyInput;
        keyboardInput.Map.Key_Z.performed += AlphaKeyInput;
        keyboardInput.Map.Key_X.performed += AlphaKeyInput;
        keyboardInput.Map.Key_C.performed += AlphaKeyInput;
        keyboardInput.Map.Key_V.performed += AlphaKeyInput;
        keyboardInput.Map.Key_B.performed += AlphaKeyInput;
        keyboardInput.Map.Key_N.performed += AlphaKeyInput;
        keyboardInput.Map.Key_M.performed += AlphaKeyInput;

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

        keyboardInput.Map.Key_Backspace.performed += BackspaceKeyInput;
        keyboardInput.Map.Key_Enter.performed += EnterKeyInput;
        keyboardInput.Map.Key_Esc.performed += EscapeKeyInput;
        keyboardInput.Map.Key_Space.performed += SpaceKeyInput;

        keyboardInput.Enable();
    }

    private void AlphaKeyInput(InputAction.CallbackContext ctx) => gameModeController.AlphaInput(alphaDict[ctx.action]);
    private void BackspaceKeyInput(InputAction.CallbackContext ctx) => gameModeController.DeleteInput();
    private void EnterKeyInput(InputAction.CallbackContext ctx) => gameModeController.EnterInput();
    private void SpaceKeyInput(InputAction.CallbackContext ctx) => gameModeController.SkipInput();
    private void EscapeKeyInput(InputAction.CallbackContext ctx) => gameModeController.ExitInput();
}
