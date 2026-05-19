using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealthView : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private List<GameObject> hearts;

    void OnEnable()
    {
        GameManager.OnHealthLost += HandlePlayerHeatlhLost;
        GameManager.OnHealthRegen += HandlePlayerHealthRegen;
    }

    void OnDisable()
    {
        GameManager.OnHealthLost -= HandlePlayerHeatlhLost;
        GameManager.OnHealthRegen -= HandlePlayerHealthRegen;
    }

    void Start()
    {
        // HandlePlayerHeatlhChange(GameManager.Instance.currentHealth);

        if (GameManager.Instance.currentHealth < hearts.Count)
        {
            for(int i = GameManager.Instance.currentHealth; i < hearts.Count; i++)
            {
                hearts[i].GetComponent<HeartImage>().ChangeToEmptyHeart();
            }
        }
    }

    private void HandlePlayerHeatlhLost(int health)
    {
        // healthText.text = $"Health: {health}";

        if (health >= hearts.Count) return;

        hearts[health].GetComponent<HeartImage>().ChangeToEmptyHeart();
    }

    private void HandlePlayerHealthRegen(int health)
    {
        hearts[health - 1].GetComponent<HeartImage>().ChangeToFullHeart();
    }
}
