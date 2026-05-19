using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverView : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private TextMeshProUGUI scoreText;

    void Awake()
    {
        playAgainButton.onClick.AddListener(OnPlayAgainPressed);
        menuButton.onClick.AddListener(OnMenuPressed);
    }

    void Start()
    {
        scoreText.text = $"Score: {GameManager.Instance.currentScore}";
    }

    private void OnPlayAgainPressed()
    {
        ResetPlayerPersistence();
        SceneManager.LoadScene("Level 1");
    }

    private void OnMenuPressed()
    {
        ResetPlayerPersistence();
        SceneManager.LoadScene("Menu");
        // Debug.Log("Load Menu scene");
    }

    private void ResetPlayerPersistence()
    {
        GameManager.Instance.ResetCurrentScore();
        GameManager.Instance.ResetCurrentHealth();
    }
}
