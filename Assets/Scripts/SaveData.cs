using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveData
{
    public Tuple<string, int, int, int> casualTopScore;
    public Tuple<string, int, int, int> normalTopScore;
    public Tuple<string, int, int, int> advanceTopScore;

    public Tuple<string, int, int, int>[] previousScores = new[] {
        Tuple.Create("None", 0, 0, 0),
        Tuple.Create("None", 0, 0, 0),
        Tuple.Create("None", 0, 0, 0),
        Tuple.Create("None", 0, 0, 0),
        Tuple.Create("None", 0, 0, 0),
        Tuple.Create("None", 0, 0, 0),
        };
}