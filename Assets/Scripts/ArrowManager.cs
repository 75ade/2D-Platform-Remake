using System;
using UnityEngine;

public class ArrowManager : MonoBehaviour
{   
    [Header("Arrow Pool Reference")]
    [SerializeField] private ObjectPool arrowPool;
    
    //++++ Events ++++
    public event Action<int> OnArrowAmountChanged;
    public event Action OnOutOfArrow;

    private int maxArrowAmount;
    private int currentArrowAmount;

    void Awake()
    {
        maxArrowAmount = arrowPool.GetPoolSize();
        currentArrowAmount = arrowPool.GetPoolSize();
    }

    public void ChangeArrowAmount(bool isAdding)
    {
        if (isAdding)  currentArrowAmount++;
        else    currentArrowAmount--;


        if (currentArrowAmount <= 0)    OnOutOfArrow?.Invoke();
        else    OnArrowAmountChanged?.Invoke(currentArrowAmount);
    }

    public int GetMaxArrowAmount()
    {
        return maxArrowAmount;
    }
}
