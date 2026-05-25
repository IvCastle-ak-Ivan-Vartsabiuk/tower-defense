using UnityEngine;
using System;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int initialMoney = 500;
    [SerializeField] private int initialHealth = 20;

    private int currentMoney;
    private int currentHealth;
    private bool isGameOver = false;
    private bool isGameWon = false;

    public event Action<int> OnHealthChanged;
    public event Action<int> OnMoneyChanged;
    public event Action OnGameOver;
    public event Action OnGameWon;
    public event Action<float> OnGameSpeedChanged;

    private float gameSpeed = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        currentMoney = initialMoney;
        currentHealth = initialHealth;

        Debug.Log("✓ GameManager initialized");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetGameSpeed(0.5f);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetGameSpeed(1f);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SetGameSpeed(2f);
    }

    public bool TrySpendMoney(int amount)
    {
        if (currentMoney >= amount)
        {
            currentMoney -= amount;
            OnMoneyChanged?.Invoke(currentMoney);
            Debug.Log($"💰 Spent ${amount}. Remaining: ${currentMoney}");
            return true;
        }

        Debug.Log($"❌ Not enough money. Need ${amount}, have ${currentMoney}");
        return false;
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        OnMoneyChanged?.Invoke(currentMoney);
        Debug.Log($"💰 Earned ${amount}. Total: ${currentMoney}");
    }

    public int GetCurrentMoney() => currentMoney;

    public void TakeDamage(int damage)
    {
        if (isGameOver) return;

        currentHealth -= damage;
        OnHealthChanged?.Invoke(currentHealth);
        Debug.Log($"❤️ Health: {currentHealth}/{initialHealth}");

        if (currentHealth <= 0)
        {
            EndGame(false);
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, initialHealth);
        OnHealthChanged?.Invoke(currentHealth);
    }

    public int GetCurrentHealth() => currentHealth;

    public void EndGame(bool playerWon)
    {
        if (isGameOver) return;

        isGameOver = true;
        isGameWon = playerWon;
        Time.timeScale = 0f;

        if (playerWon)
        {
            Debug.Log("🎉 VICTORY! All waves defeated!");
            OnGameWon?.Invoke();
        }
        else
        {
            Debug.Log("💀 GAME OVER! Health reached 0!");
            OnGameOver?.Invoke();
        }
    }

    public void ResetGame()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        isGameWon = false;
        currentMoney = initialMoney;
        currentHealth = initialHealth;

        OnMoneyChanged?.Invoke(currentMoney);
        OnHealthChanged?.Invoke(currentHealth);
        Debug.Log("✓ Game reset");
    }

    public bool IsGameOver() => isGameOver;
    public bool IsGameWon() => isGameWon;

    public void SetGameSpeed(float speed)
    {
        gameSpeed = speed;
        Time.timeScale = speed;
        OnGameSpeedChanged?.Invoke(speed);
        Debug.Log($"⏱️ Game speed: {speed}x");
    }

    public float GetGameSpeed() => gameSpeed;
}
