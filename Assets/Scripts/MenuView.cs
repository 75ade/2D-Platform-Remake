using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuView : MonoBehaviour
{
    
    [Header("UI Reference")]
    [SerializeField] private Button playButton;

    void Awake()
    {
        playButton.onClick.AddListener(OnPlayPressed);
    }

    private void OnPlayPressed()
    {
        SceneManager.LoadScene("Level 1");
    }
}