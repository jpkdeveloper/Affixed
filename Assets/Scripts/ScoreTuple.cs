using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ScoreTuple
{
    public string mode;
    public int score;
    public int words;
    public int skips;

    public ScoreTuple()
    {
        mode = "None";
        score = 0;
        words = 0;
        skips = 0;
    }

    public ScoreTuple(string mode, int score, int words, int skips)
    {
        this.mode = mode;
        this.score = score;
        this.words = words;
        this.skips = skips;
    }
}
