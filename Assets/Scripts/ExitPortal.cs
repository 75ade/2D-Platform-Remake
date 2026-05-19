using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitPortal : MonoBehaviour
{
    [SerializeField] private BoxCollider2D boxCollider;
    PlayerStateManager playerStateManager;
    private const int FinalSceneIndex = 3;

    void Awake()
    {
        playerStateManager = FindFirstObjectByType<PlayerStateManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {   
            playerStateManager.DisablePlayer();
            LoadNextLevel();
        }
    }

    private void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (currentSceneIndex == FinalSceneIndex) SceneManager.LoadScene(1);
        else    SceneManager.LoadScene(currentSceneIndex + 1);
    }
}
