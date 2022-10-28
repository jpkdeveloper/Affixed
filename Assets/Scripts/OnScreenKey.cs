using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OnScreenKey : MonoBehaviour
{
    [SerializeField] TMP_InputField textField;

    public void KeyInput(string keyValue)
    {
        textField.text += keyValue;
    }

    public void BackspaceInput()
    {
        if (textField.text.Length > 0)
        {
            Debug.Log("CHECK");
            textField.text = textField.text.Remove(textField.text.Length - 1, 1);
        }
    }
}
