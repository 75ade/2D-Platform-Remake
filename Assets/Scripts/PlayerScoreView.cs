using TMPro;
using UnityEngine;

public class PlayerScoreView : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI scoreText;


    void OnEnable()
    {
        GameManager.OnScoreChanged += HandleScoreChanged;
    }

    void OnDisable()
    {
        GameManager.OnScoreChanged -= HandleScoreChanged;
    }

    void Start()
    {
        HandleScoreChanged(GameManager.Instance.currentScore);
    }

    private void HandleScoreChanged(int score)
    {
        scoreText.text = $"Score: {score}";
    }
}
