using UnityEngine;

public class PlayerRunState : PlayerBaseState
{
    private static int RunningHash = Animator.StringToHash("Run");

    // private Vector2 moveInput;
    // private bool isJumpPressed = false;
    
    public override void EnterState(PlayerStateManager player)
    {
        player.animator.Play(RunningHash);
        PlayRunSFX(player);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        // moveInput = player.inputActions.Player.Move.ReadValue<Vector2>();

        // if (player.moveInput.x != 0)
        // {
            
        //     FlipSprite(player);
        //     MovePlayer(player);
        //     // return;
        // }
        
        // Remain idle while moving
        if (player.moveInput == Vector2.zero)
        {
            StopPlayer(player);
            player.SwitchState(player.IdlingState);
            return;
        }

        // Jump while running
        // isJumpPressed = player.inputActions.Player.Jump.IsPressed();
        if (player.isJumpPressed && player.IsGrounded() && !player.isTouchingLadder)
        {
            player.SwitchState(player.JumpingState);
            return;
        }

        // Collide with ladder while running
        if (player.isTouchingLadder && player.moveInput.y != 0)
        {
            player.SwitchState(player.ClimbingState);
            return;
        }

        // Attack while running
        if (player.isAttackPressed)
        {
            player.SwitchState(player.AttackingState);
            return;
        }

        // Take damage while running
        if (player.takeDamage)
        {
            player.SwitchState(player.HurtingState);
            return;
        }

        FlipSprite(player);
        MovePlayer(player);
    }

    private void MovePlayer(PlayerStateManager player)
    {
        player.rigidBody.linearVelocity = new Vector2(player.moveInput.x * player.moveSpeed, player.rigidBody.linearVelocity.y);
        
        // Vector2 targetPosition = player.rigidBody.position + new Vector2(player.moveInput.x * player.moveSpeed * Time.fixedDeltaTime, 0f);
        // player.rigidBody.MovePosition(targetPosition);
    }

    private void StopPlayer(PlayerStateManager player)
    {
        player.rigidBody.linearVelocity = Vector2.zero;
    }

    private void FlipSprite(PlayerStateManager player)
    {
        player.sprite.transform.localScale = new Vector2(Mathf.Sign(player.moveInput.x), 1f);
    }

    private void PlayRunSFX(PlayerStateManager player)
    {
        player.audioSource.clip = player.runSFX;
        player.audioSource.loop = true;
        player.audioSource.Play();
    }
}