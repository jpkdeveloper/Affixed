using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public ScoreTuple casualTopScore = new("Casual", 0, 0, 0);
    public ScoreTuple normalTopScore = new("Normal", 0, 0, 0);
    public ScoreTuple advanceTopScore = new("Advance", 0, 0, 0);

    public ScoreTuple[] previousScores = new ScoreTuple[6];
}