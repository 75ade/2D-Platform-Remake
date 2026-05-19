using UnityEngine;
using UnityEngine.UI;

public class HeartImage : MonoBehaviour
{
    [SerializeField] private Sprite emptyHeart;
    private Sprite fullHeart;
    private Image image;

    void Awake()
    {
        image = gameObject.GetComponent<Image>();
        fullHeart = image.sprite;
    }

    public void ChangeToEmptyHeart()
    {
        image.sprite = emptyHeart;
    }

    public void ChangeToFullHeart()
    {
        image.sprite = fullHeart;
    }
}
