using System.IO;
using UnityEngine;

[System.Serializable]
public class ScoreSaveData
{
    public int highScore;
    public int lastScore;
}

public static class SaveSystem
{
    private static readonly string SavePath = Path.Combine(Application.persistentDataPath, "scoreData.json");

    public static void SaveScore(int currentScore)
    {
        ScoreSaveData data = LoadData();
        data.lastScore = currentScore;

        if (currentScore > data.highScore)
        {
            data.highScore = currentScore;
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log($"Score saved to: {SavePath}");
    }

    public static ScoreSaveData LoadData()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            ScoreSaveData data = JsonUtility.FromJson<ScoreSaveData>(json);
            return data ?? new ScoreSaveData();
        }

        return new ScoreSaveData();
    }

    public static void ResetSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
        }
    }
}
