using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    public enum MenuState
    {
        None,
        MainMenu,
        Paused,
        GameOver
    }

    public MenuState CurrentMenu { get; private set; }
    public bool IsAnyMenuOpen => CurrentMenu != MenuState.None;

    public static event Action<MenuState, MenuState> OnMenuStateChanged;
    public static event Action<bool> OnAnyMenuOpenChanged;

    [Header("UI Display Elements")]
    [SerializeField] private TextMeshProUGUI weaponNameText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI gameOverHighScoreText;

    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameplayHUD;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            UpdateHighScoreUI(GameManager.Instance.HighScore);
        }

        SetMenuState(MenuState.MainMenu, forceNotify: true);
    }

    private void OnEnable()
    {
        if (Instance != this) return;

        PlayerAttack.OnWeaponChanged += UpdateWeaponUI;
        GameManager.OnScoreChanged += UpdateScoreUI;
        GameManager.OnHighScoreChanged += UpdateHighScoreUI;
        GameManager.OnGameOverTriggered += GameOver;
    }

    private void OnDisable()
    {
        if (Instance != this) return;

        PlayerAttack.OnWeaponChanged -= UpdateWeaponUI;
        GameManager.OnScoreChanged -= UpdateScoreUI;
        GameManager.OnHighScoreChanged -= UpdateHighScoreUI;
        GameManager.OnGameOverTriggered -= GameOver;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void SetMenuState(MenuState newMenu, bool forceNotify = false)
    {
        if (CurrentMenu == newMenu && !forceNotify) return;

        MenuState previousMenu = CurrentMenu;
        bool wasMenuOpen = IsAnyMenuOpen;

        CurrentMenu = newMenu;
        bool isMenuOpen = IsAnyMenuOpen;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        mainMenuPanel.SetActive(newMenu == MenuState.MainMenu);
        gameplayHUD.SetActive(newMenu == MenuState.None || newMenu == MenuState.Paused);
        pausePanel.SetActive(newMenu == MenuState.Paused);
        gameOverPanel.SetActive(newMenu == MenuState.GameOver);

        OnMenuStateChanged?.Invoke(previousMenu, CurrentMenu);

        if (wasMenuOpen != isMenuOpen || forceNotify)
            OnAnyMenuOpenChanged?.Invoke(isMenuOpen);
    }

    public void StartGame()
    {
        GameManager.Instance.ResetScore();
        SetMenuState(MenuState.None);
    }

    public void Pause()
    {
        if (CurrentMenu == MenuState.None) SetMenuState(MenuState.Paused);
        else if (CurrentMenu == MenuState.Paused) SetMenuState(MenuState.None);
    }

    public void ResumeGame()
    {
        if (CurrentMenu == MenuState.Paused) SetMenuState(MenuState.None);
    }

    public void GameOver()
    {
        if (CurrentMenu == MenuState.None) SetMenuState(MenuState.GameOver);
    }

    public void ReturnToMainMenu()
    {
        GameManager.Instance.ReloadGame();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void UpdateWeaponUI(string activeWeaponName)
    {
        if (weaponNameText != null) weaponNameText.text = $"Weapon: {activeWeaponName}";
    }

    private void UpdateScoreUI(int currentScore)
    {
        if (scoreText != null) scoreText.text = $"Score: {currentScore}";
    }

    private void UpdateHighScoreUI(int highScore)
    {
        string formatted = $"High Score: {highScore}";
        if (highScoreText != null) highScoreText.text = formatted;
        if (gameOverHighScoreText != null) gameOverHighScoreText.text = formatted;
    }
}
