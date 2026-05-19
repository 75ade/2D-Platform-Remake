using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ArrowView : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI arrowText;

    [Header("Arrow Manager Reference")]
    [SerializeField] private ArrowManager arrowManager;

    void OnEnable()
    {
        arrowManager.OnArrowAmountChanged += HandleArrowChanged;
        arrowManager.OnOutOfArrow += HandleOutOfArrow;
    }

    void OnDisable()
    {
        arrowManager.OnArrowAmountChanged -= HandleArrowChanged;
        arrowManager.OnOutOfArrow -= HandleOutOfArrow;
    }

    void Start()
    {
        HandleArrowChanged(arrowManager.GetMaxArrowAmount());
    }

    public void HandleArrowChanged(int currentArrowAmount)
    {
        arrowText.text = $"Arrow: {currentArrowAmount}/{arrowManager.GetMaxArrowAmount()}";
    }
    
    public void HandleOutOfArrow()
    {
        arrowText.text = "Out of arrow!";
    }

}
