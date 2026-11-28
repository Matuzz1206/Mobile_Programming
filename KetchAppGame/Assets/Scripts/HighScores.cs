using UnityEngine;
using System.Collections.Generic;

public static class HighScores
{
    const int Max = 5;
    static List<int> scores;

    static void Load()
    {
        if (scores != null) return;
        scores = new List<int>();
        for (int i = 0; i < Max; i++)
            scores.Add(PlayerPrefs.GetInt("hs" + i, 0));
    }

    public static int Best
    {
        get { Load(); return scores[0]; }
    }

    public static int Get(int index)
    {
        Load();
        return scores[index];
    }

    public static int Add(int score)
    {
        Load();
        int rank = -1;
        for (int i = 0; i < Max; i++)
        {
            if (score > scores[i]) { rank = i; break; }
        }

        if (rank >= 0)
        {
            scores.Insert(rank, score);
            scores.RemoveAt(Max);
            for (int i = 0; i < Max; i++)
                PlayerPrefs.SetInt("hs" + i, scores[i]);
            PlayerPrefs.Save();
        }
        return rank;
    }
}