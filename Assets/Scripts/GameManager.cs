using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public bool IsGameplayActive { get; private set; }

    public static event Action<int> OnScoreChanged;
    public static event Action<int> OnHighScoreChanged;
    public static event Action OnGameOverTriggered;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            LoadSavedScore();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadSavedScore()
    {
        ScoreSaveData data = SaveSystem.LoadData();
        HighScore = data.highScore;
        OnHighScoreChanged?.Invoke(HighScore);
    }

    private void OnEnable()
    {
        if (Instance != this) return;
        UIManager.OnAnyMenuOpenChanged += HandleMenuVisibilityChanged;
    }

    private void OnDisable()
    {
        if (Instance != this) return;
        UIManager.OnAnyMenuOpenChanged -= HandleMenuVisibilityChanged;
    }

    private void HandleMenuVisibilityChanged(bool isMenuOpen)
    {
        IsGameplayActive = !isMenuOpen;
        Time.timeScale = isMenuOpen ? 0f : 1f;
    }

    public void TriggerGameOver()
    {
        if (!IsGameplayActive) return;

        SaveSystem.SaveScore(Score);
        OnGameOverTriggered?.Invoke();
    }

    public void AddScore(int amount)
    {
        if (!IsGameplayActive || amount <= 0) return;

        Score += amount;
        OnScoreChanged?.Invoke(Score);

        if (Score > HighScore)
        {
            HighScore = Score;
            SaveSystem.SaveScore(Score);
            OnHighScoreChanged?.Invoke(HighScore);
        }
    }

    public void ResetScore()
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score);
    }

    public void ReloadGame()
    {
        SaveSystem.SaveScore(Score);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
