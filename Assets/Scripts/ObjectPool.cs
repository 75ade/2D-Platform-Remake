using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private int poolSize = 10;
    [SerializeField] private bool isExpandable = false;
    [SerializeField] private GameObject prefab;

    private Queue<GameObject> pool = new Queue<GameObject>();

    void Awake()
    {
        if (prefab == null)
        {
            Debug.Log("Prefab must not be null");
            return;
        }

        for (int i = 0; i < poolSize; i++)
        {
            AddObjectToPool();
        }
    }

    public GameObject GetObject()
    {
        GameObject obj = null;

        if (pool.Count == 0)
        {
            Debug.Log("Pool is empty");
            return obj;
        }
        else if (isExpandable)
        {
            obj = AddObjectToPool();
        }
        else
        {
            obj = pool.Dequeue();
        }

        obj.SetActive(true);
        return obj;
    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }

    private GameObject AddObjectToPool()
    {
        GameObject obj = Instantiate(prefab, transform);
        obj.SetActive(false);
        pool.Enqueue(obj);
        
        return obj;
    }
    
    public int GetPoolSize()
    {
        return poolSize;
    }

    public Queue<GameObject> GetPool()
    {
        return pool;
    }

    // public int FindDisabledArrow()
    // {
    //     int count = 0;
    //     foreach(GameObject obj in pool)
    //     {
    //         if (obj.activeInHierarchy)  count++;
    //     }

    //     return count;
    // }
}