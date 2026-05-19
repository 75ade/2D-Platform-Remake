using Unity.VisualScripting;
using UnityEngine;

public class ArrowSpawner : MonoBehaviour
{
    [SerializeField] private ObjectPool pool;
    [SerializeField] private ArrowManager arrowManager;

    private AudioManager audioManager;

    void Awake()
    {
        audioManager = FindFirstObjectByType<AudioManager>();
    }

    public void SpawnArrow(float xDirection, Vector2 position)
    {
        GameObject arrow = pool.GetObject();

        if (arrow != null)
        {
            arrow.GetComponent<Arrow>().Initialize(xDirection);
            arrow.transform.localScale = new Vector2(xDirection, 1f);
            arrow.transform.SetPositionAndRotation(position, Quaternion.identity);

            arrowManager.ChangeArrowAmount(isAdding: false);
            audioManager.PlayAttackSFX();
        }
    }
}