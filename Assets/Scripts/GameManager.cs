using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //++++ Persist health, score over scenes ++++
    public static GameManager Instance { get; private set; }

    [Header("Player's max health")]
    [SerializeField] private int maxHealth = 3;

    // [Header("Score per coin")]
    // [SerializeField] private int scorePerCoin = 100;

    [HideInInspector] public int currentHealth;
    [HideInInspector] public int currentScore;
    
    //++++ Events ++++
    public static event Action<int> OnHealthLost;
    public static event Action<int> OnHealthRegen;
    public static event Action<int> OnScoreChanged;
    

    void Awake()
    {
        InitSingleton();
    }

    private void InitSingleton()
    {
        if (Instance != null)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            ResetCurrentHealth();
            ResetCurrentScore();
        }
    }

    public void LoseHealth()
    {
        currentHealth--;
        if (currentHealth >= 0) OnHealthLost?.Invoke(currentHealth);
        else    OnHealthLost?.Invoke(0);
    }

    public void RegenerateHealth()
    {
        if (currentHealth < maxHealth)
        {
            currentHealth++;
            OnHealthRegen?.Invoke(currentHealth);
        } 
    }

    public void AddScore(int scoreToAdd)
    {
        currentScore += scoreToAdd;
        OnScoreChanged?.Invoke(currentScore);
    }

    //++++ Methods for resetting HP and score ++++
    public void ResetCurrentHealth()
    {
        currentHealth = maxHealth;
    }

    public void ResetCurrentScore()
    {
        currentScore = 0;
    }
}
