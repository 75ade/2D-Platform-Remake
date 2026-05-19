using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int scorePerCoin = 100;
    private AudioManager audioManager;
    private bool isCollected = false;

    void Awake()
    {
        audioManager = FindFirstObjectByType<AudioManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isCollected)
        {
            isCollected = true;
            gameObject.SetActive(false);

            audioManager.PlayCoinPickUpSFX();
            GameManager.Instance.AddScore(scorePerCoin);
        }
    }

    public int GetScorePerCoin()
    {
        return scorePerCoin;
    }
}
