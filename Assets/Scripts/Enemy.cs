using UnityEngine;

public class Enemy : MonoBehaviour
{
    private ObjectPool enemyPool;

    void Awake()
    {
        enemyPool = GetComponentInParent<ObjectPool>();
    }

    public void Despawn()
    {
        enemyPool.ReturnObject(gameObject);
    }
}
