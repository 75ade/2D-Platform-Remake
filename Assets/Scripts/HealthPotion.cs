using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    private AudioManager audioManager;
    private bool isPickedUp = false;

    void Awake()
    {
        audioManager = FindFirstObjectByType<AudioManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isPickedUp)
        {
            isPickedUp = true;
            GameManager.Instance.RegenerateHealth();

            audioManager.PlayHealthRegenSFX();
            gameObject.SetActive(false);
        }
    }
}
