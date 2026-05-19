using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private ObjectPool enemyPool;

    void Start()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        GameObject enemy = enemyPool.GetObject();
        enemy.transform.SetLocalPositionAndRotation(transform.position, transform.rotation);
    }
}
