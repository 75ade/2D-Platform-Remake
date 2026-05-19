using System;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyStateManager : MonoBehaviour
{
    //------------------------------------------------------------------------------------------------------------
    //++++ Enemy States Instantiation ++++
    //------------------------------------------------------------------------------------------------------------
    EnemyBaseState currentState;
    public EnemyIdleState IdlingState = new EnemyIdleState();
    public EnemyRunState RunningState = new EnemyRunState();
    public EnemyDeadState DeadState = new EnemyDeadState();

    //------------------------------------------------------------------------------------------------------------
    //++++ References ++++
    //------------------------------------------------------------------------------------------------------------
    
    //++++ Animations ++++
    [Header("Animation References")]
    [SerializeField] public Animator animator;

    //++++ Audio ++++
    [SerializeField] public AudioSource audioSource;

    [Header("SFX Clip")]
    [SerializeField] public AudioClip runSFX;
    
    //++++ Control Velocity ++++
    [SerializeField] public Rigidbody2D rigidBody;

    //++++ Collider ++++
    [SerializeField] private BoxCollider2D wallDetectCollider;
    // Capsule Collider = Body Collider

    //------------------------------------------------------------------------------------------------------------
    //++++ Parameters Modification ++++
    //------------------------------------------------------------------------------------------------------------
    [Header("Parameters Modification")]
    //++++ Move ++++
    [SerializeField] public float moveSpeed = 5f;

    //++++ Idling time ++++
    [SerializeField] public float idleDuration = 3f;

    //++++ Enemy controller for despawning ++++
    [SerializeField] public Enemy enemyController;

    //------------------------------------------------------------------------------------------------------------
    //++++ Others ++++
    //------------------------------------------------------------------------------------------------------------
    [HideInInspector] public bool isTouchingWall = false;
    [HideInInspector] public Vector2 facingDirection = Vector2.right;
    [HideInInspector] public bool isAlive = true;

    void Start()
    {
        currentState = IdlingState;
        currentState.EnterState(this);
    }

    void Update()
    {
        currentState.UpdateState(this);
    }

    public void SwitchState(EnemyBaseState newState)
    {
        currentState = newState;
        newState.EnterState(this);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            if (facingDirection == Vector2.right)
            {
                facingDirection = Vector2.left;
            }
            else
            {
                facingDirection = Vector2.right;
            }

            isTouchingWall = true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Platform"))
        {
            isTouchingWall = false;
        }
    }

    void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("Arrow"))
        {
            isAlive = false;
            Debug.Log("Hit by Arrow");
        }    
    }
}
