
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("UI Display Elements")]
    [SerializeField] private TextMeshProUGUI weaponNameText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("UI Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        PlayerAttack.OnWeaponChanged += UpdateWeaponUI;
    }

    private void OnDisable()
    {
        PlayerAttack.OnWeaponChanged -= UpdateWeaponUI;
    }

    // WEAPON UI
    private void UpdateWeaponUI(string activeWeaponName)
    {
        if (weaponNameText != null)
            weaponNameText.text = "Weapon: " + activeWeaponName;

        Debug.Log("UI Updated: Active Weapon - " + activeWeaponName);
    }

    // SCORE UI
    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    // PAUSE UI
    public void ShowPausePanel(bool show)
    {
        if (pausePanel != null)
            pausePanel.SetActive(show);
    }

    // GAME OVER UI
    public void ShowGameOverPanel()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }
}
