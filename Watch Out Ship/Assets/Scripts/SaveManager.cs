using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int totalCoins;
    public int bestCoins;
    public float bestTime;
    public int runsPlayed;
    public int livesLevel;
    public int speedLevel;
    public int magnetLevel;
    public int multLevel;
}

public static class SaveManager
{
    static SaveData data;
    static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static SaveData Data
    {
        get { if (data == null) Load(); return data; }
    }

    public static void Load()
    {
        try
        {
            if (File.Exists(FilePath))
                data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
        }
        catch (System.Exception e) { Debug.LogWarning("Load failed: " + e.Message); }

        if (data == null) data = new SaveData();
    }

    public static void Save()
    {
        try { File.WriteAllText(FilePath, JsonUtility.ToJson(Data)); }
        catch (System.Exception e) { Debug.LogWarning("Save failed: " + e.Message); }
    }

    // Wipes all progress (coins, upgrades, best scores) and saves the empty data
    public static void Reset()
    {
        data = new SaveData();
        Save();
    }
}