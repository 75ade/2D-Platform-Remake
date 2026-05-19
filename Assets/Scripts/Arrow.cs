using UnityEngine;

public class Arrow : MonoBehaviour
{
    // [SerializeField] private float damage = 10f;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float existTime = 5f;

    private AudioManager audioManager;
    private ArrowManager arrowManager;
    private ObjectPool pool;
    private Rigidbody2D rigidBody;
    private float xDirection;
    private float timer;

    private bool doHitEnemy = false;

    //++++ Monobehaviour's methods ++++
    void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        pool = GetComponentInParent<ObjectPool>();
        arrowManager = FindFirstObjectByType<ArrowManager>();
        audioManager = FindFirstObjectByType<AudioManager>();
    }

    void OnEnable()
    {
        timer = 0f;
        doHitEnemy = false;
    }

    void Update()
    {
        Shoot();
        timer += Time.deltaTime;

        if (timer >= existTime || doHitEnemy)
        {
            pool.ReturnObject(gameObject);
            arrowManager.ChangeArrowAmount(isAdding: true);
            return;
        }
    }

    //++++ Detect collision with enemy ++++
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            doHitEnemy = true;
            audioManager.PlayArrowHitEnemySFX(gameObject.transform);
        }
        else if (collision.gameObject.CompareTag("Platform"))
        {
            audioManager.PlayArrowHitPlatformSFX(gameObject.transform);
        }
    }


    //++++ Asigning player's facing direction ++++
    public void Initialize(float xDirection)
    {
        this.xDirection = xDirection;
        Debug.Log($"Value of xDirection = {xDirection}");
    }

    //++++ Helpers ++++
    private void Shoot()
    {
        rigidBody.linearVelocity = new Vector2(xDirection * speed, 0f);
    }
}
