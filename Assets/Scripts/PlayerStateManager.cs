using System;
using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    //------------------------------------------------------------------------------------------------------------
    //++++ States Instantiation ++++
    //------------------------------------------------------------------------------------------------------------
    PlayerBaseState currentState;
    public PlayerIdleState IdlingState = new PlayerIdleState();
    public PlayerRunState RunningState = new PlayerRunState();
    public PlayerJumpState JumpingState = new PlayerJumpState();
    public PlayerClimbState ClimbingState = new PlayerClimbState();
    public PlayerAttackState AttackingState = new PlayerAttackState();
    public PlayerHurtState HurtingState = new PlayerHurtState();
    public PlayerDeadState DeadState = new PlayerDeadState();
    public PlayerRollState RollingState = new PlayerRollState();

    //------------------------------------------------------------------------------------------------------------
    //++++ References ++++
    //------------------------------------------------------------------------------------------------------------
    
    //++++ For controlling player's animation ++++
    [Header("Animation References")]
    [SerializeField] public Animator animator;

    //++++ For controlling SFX ++++
    [Header("Audio References")]
    [SerializeField] public AudioSource audioSource;

    [Header("SFX References")]
    [SerializeField] public AudioClip runSFX;
    [SerializeField] public AudioClip jumpSFX;
    [SerializeField] public AudioClip hurtSFX;
    [SerializeField] public AudioClip deadSFX;
    [SerializeField] public AudioClip climbSFX;

    //++++ Used to control the velocity ++++
    [Header("Rigid Body")]  
    [SerializeField] public Rigidbody2D rigidBody;
    
    //++++ Used to flip the visua/sprite when moving along certain direction ++++
    [Header("Visual")]      
    [SerializeField] public GameObject sprite;

    //++++ Used to control how the player jumps ++++
    [Header("Jump")]
    [SerializeField] public float jumpSpeed = 25f;
    [SerializeField] public BoxCollider2D feetCollider;
    [SerializeField] public LayerMask groundLayer;
    // [SerializeField] public CapsuleCollider2D bodyCollider;


    //++++ Used for controlling how fast the player can move ++++
    [Header("Movement")]
    [SerializeField] public float moveSpeed = 10f;

    //++++ Used to control and spawn arrows ++++
    [Header("Attack")]
    [SerializeField] public ArrowSpawner arrowSpawner;
    [SerializeField] public GameObject bow;

    //++++ Used to control current health and UI ++++
    [Header("Health")]
    [SerializeField] public Vector2 deathKick;
    [SerializeField] public float invincibleTime;
    
    //++++ Detect and update input from the player ++++
    private PlayerInputActions inputActions;

    // ++++ Other properties to help in each certain state ++++
    [HideInInspector] public Vector2 moveInput;
    [HideInInspector] public bool isJumpPressed;

    [HideInInspector] public Vector2 facingDirection = Vector2.right;

    [HideInInspector] public bool isAttackPressed;
    
    [HideInInspector] public bool isTouchingLadder;

    [HideInInspector] public bool takeDamage = false;

    private float previousGravityScale;

    void Awake()
    {
        InitInputAction();
        ResetGravityScale();
    }

    void Start()
    {
        currentState = IdlingState;
        currentState.EnterState(this);
    }

    void Update()
    {
        UpdateInput();
        UpdateFacingDirection();

        currentState.UpdateState(this);
        // Debug.Log($"isTouchingLadder: {isTouchingLadder}");
    }

    // void FixedUpdate()
    // {
    //     UpdateInput();
    //     UpdateFacingDirection();

    //     currentState.UpdateState(this);
    // }

    //++++ Transition method ++++
    public void SwitchState(PlayerBaseState state)
    {
        currentState = state;
        state.EnterState(this);
    }

    //++++ Trigger/Collider detect ++++
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isTouchingLadder = true;
            rigidBody.gravityScale = 0;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        switch (collision.tag)
        {
            case "Ladder":
                isTouchingLadder = false;
                rigidBody.gravityScale = previousGravityScale;
                break;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Hazards"))
        {
            takeDamage = true;
            return;
        }
    }

    // ++++ Helpers ++++
    private void InitInputAction()
    {
        inputActions = new PlayerInputActions();
        inputActions.Enable();
    }

    public bool IsGrounded()
    {
        return Physics2D.IsTouchingLayers(feetCollider, groundLayer);
    }

    private void ResetGravityScale()
    {
        previousGravityScale = rigidBody.gravityScale;
    }

    private void UpdateInput()
    {
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        isJumpPressed = inputActions.Player.Jump.IsPressed();
        isAttackPressed = inputActions.Player.Attack.WasPressedThisFrame();
    }

    private void UpdateFacingDirection()
    {
        if (moveInput.x == 1)   facingDirection = Vector2.right;
        else if (moveInput.x == -1) facingDirection = Vector2.left;
    }

    public void DisablePlayer()
    {
        inputActions.Disable();
        gameObject.SetActive(false);
    }

    public void StopAudioSource()
    {
        audioSource.Stop();
    }
}
