using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game Mode")]
public class GameModeSO : ScriptableObject
{
    [SerializeField] private int id;
    [SerializeField] private string modeName;
    [SerializeField] private int maxTime;
    [SerializeField] private Color color;
    [SerializeField] Gradient gradient;

    public int ID => id;
    public string ModeName => modeName;
    public int MaxTime => maxTime;
    public Color Color => color;
    public Gradient Gradient => gradient;


    //add difficulty to the game mode somehow in here

    private void OnValidate()
    {
        modeName = name;
    }
}
