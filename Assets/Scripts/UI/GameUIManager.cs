using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class GameUIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameWonPanel;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI gameWonText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private WaveManager waveManager;

    private void Start()
    {
        waveManager = FindObjectOfType<WaveManager>();

        GameManager.Instance.OnHealthChanged += UpdateHealthDisplay;
        GameManager.Instance.OnMoneyChanged += UpdateMoneyDisplay;
        GameManager.Instance.OnGameOver += ShowGameOverScreen;
        GameManager.Instance.OnGameWon += ShowGameWonScreen;
        GameManager.Instance.OnGameSpeedChanged += UpdateSpeedDisplay;

        if (waveManager != null)
        {
            waveManager.OnWaveChanged += UpdateWaveDisplay;
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(MainMenu);
        }

        UpdateHealthDisplay(GameManager.Instance.GetCurrentHealth());
        UpdateMoneyDisplay(GameManager.Instance.GetCurrentMoney());
        UpdateSpeedDisplay(1f);

        Debug.Log("✓ GameUIManager initialized");
    }

    public void UpdateHealthDisplay(int health)
    {
        if (healthText != null)
        {
            healthText.text = $"Health: {health}";
        }
    }

    public void UpdateMoneyDisplay(int money)
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${money}";
        }
    }

    public void UpdateWaveDisplay(int wave)
    {
        if (waveText != null)
        {
            waveText.text = $"Wave: {wave}/5";
        }
    }

    public void UpdateSpeedDisplay(float speed)
    {
        if (speedText != null)
        {
            speedText.text = $"Speed: {speed}x (1-2-3 keys)";
        }
    }

    public void ShowGameOverScreen()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (gameOverText != null)
            {
                gameOverText.text = $"Game Over!\nFinal Money: ${GameManager.Instance.GetCurrentMoney()}";
            }
        }
        Debug.Log("📺 Game Over screen shown");
    }

    public void ShowGameWonScreen()
    {
        if (gameWonPanel != null)
        {
            gameWonPanel.SetActive(true);
            if (gameWonText != null)
            {
                gameWonText.text = $"Victory!\nFinal Money: ${GameManager.Instance.GetCurrentMoney()}";
            }
        }
        Debug.Log("📺 Victory screen shown");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnHealthChanged -= UpdateHealthDisplay;
            GameManager.Instance.OnMoneyChanged -= UpdateMoneyDisplay;
            GameManager.Instance.OnGameOver -= ShowGameOverScreen;
            GameManager.Instance.OnGameWon -= ShowGameWonScreen;
            GameManager.Instance.OnGameSpeedChanged -= UpdateSpeedDisplay;
        }

        if (waveManager != null)
        {
            waveManager.OnWaveChanged -= UpdateWaveDisplay;
        }
    }
}
