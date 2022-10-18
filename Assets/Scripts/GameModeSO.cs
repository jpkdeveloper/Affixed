using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game Mode")]
public class GameModeSO : ScriptableObject
{

    [SerializeField] private string modeName;
    [SerializeField] private int maxTime;
    [SerializeField] private int maxStrings;
    [SerializeField] private Color color;

    public string ModeName => modeName;
    public int MaxTime => maxTime;
    public int MaxStrings => maxStrings;
    public Color Color => color;


    //add difficulty to the game mode somehow in here

    private void OnValidate()
    {
        modeName = name;
    }
}
