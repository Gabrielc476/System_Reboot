using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class ScoreEntry
{
    public string playerName;
    public int kills;
    public float timeLived;
    public string date;
}

[Serializable]
public class ScoreList
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}

public static class ScoreManager
{
    private const string HighScoresKey = "HighScores";
    private const int MaxEntries = 10;

    public static List<ScoreEntry> GetHighScores()
    {
        string json = PlayerPrefs.GetString(HighScoresKey, "");
        if (string.IsNullOrEmpty(json))
        {
            return new List<ScoreEntry>();
        }

        try
        {
            ScoreList scoreList = JsonUtility.FromJson<ScoreList>(json);
            return scoreList?.entries ?? new List<ScoreEntry>();
        }
        catch (Exception ex)
        {
            Debug.LogError($"[ScoreManager] Erro ao ler high scores: {ex.Message}");
            return new List<ScoreEntry>();
        }
    }

    public static void SaveScore(string name, int kills, float timeLived)
    {
        if (string.IsNullOrEmpty(name))
        {
            name = "Mecha Pilot";
        }

        List<ScoreEntry> scores = GetHighScores();

        ScoreEntry newEntry = new ScoreEntry
        {
            playerName = name,
            kills = kills,
            timeLived = timeLived,
            date = DateTime.Now.ToString("dd/MM/yyyy")
        };

        scores.Add(newEntry);

        // Ordena por kills (maior para menor), depois por tempo (maior para menor)
        List<ScoreEntry> sortedScores = scores
            .OrderByDescending(s => s.kills)
            .ThenByDescending(s => s.timeLived)
            .Take(MaxEntries)
            .ToList();

        ScoreList scoreList = new ScoreList { entries = sortedScores };
        string json = JsonUtility.ToJson(scoreList);

        PlayerPrefs.SetString(HighScoresKey, json);
        PlayerPrefs.Save();
        Debug.Log($"[ScoreManager] Pontuação salva: {name} - Kills: {kills}, Tempo: {timeLived}s");
    }
}
