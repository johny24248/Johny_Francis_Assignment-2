using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    public GameState CurrentState { get; private set; }

    public int Score { get; private set; }

    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameplayUI;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        SetCursor();
    }

    private void Start()
    {
        Time.timeScale = 1f;

        SetCursor();

        Score = 0;
        CurrentState = GameState.MainMenu;

        mainMenuPanel.SetActive(true);
        gameplayUI.SetActive(false);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    public void StartGame()
    {
        Score = 0;
        CurrentState = GameState.Playing;

        SetCursor();

        Time.timeScale = 1f;

        mainMenuPanel.SetActive(false);
        gameplayUI.SetActive(true);

        UIManager.Instance?.UpdateScore(Score);
    }

    public void AddScore(int amount)
    {
        if (CurrentState != GameState.Playing)
            return;

        Score += amount;
        UIManager.Instance?.UpdateScore(Score);
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        SetCursor();

        CurrentState = GameState.Paused;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        SetCursor();
    }
    private void SetCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    public void GameOver()
    {
        if (CurrentState != GameState.Playing)
            return;

        SetCursor();

        CurrentState = GameState.GameOver;
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        SetCursor();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}