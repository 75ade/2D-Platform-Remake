using UnityEngine;

public class PlayerClimbState : PlayerBaseState
{
    private static int ClimbHash = Animator.StringToHash("Climb");
    private float climbSpeed = 5f;
    // private Vector2 moveInput;

    // private float previousGravityScale;

    public override void EnterState(PlayerStateManager player)
    {
        player.animator.Play(ClimbHash);
        PlayClimbSFX(player);
        // previousGravityScale = player.rigidBody.gravityScale;
    }

    public override void UpdateState(PlayerStateManager player)
    {
        Climb(player);
        
        // Move horizontally while climbing
        if (player.moveInput.x != 0)
        {
            player.SwitchState(player.RunningState);
            return;
        }

        // isJumpPressed = player.inputActions.Player.Jump.IsPressed();
        // // Jump while climbing
        // if (isJumpPressed)
        // {
        //     player.SwitchState(player.JumpingState);
        //     return;
        // }

        // Remain idle while climbing
        if (player.moveInput == Vector2.zero)
        {
            player.SwitchState(player.IdlingState);
            return;
        }

        // Attack while climbing
        if (player.isAttackPressed)
        {
            player.SwitchState(player.AttackingState);
            return;
        }
        
        // Take damage while climbing
        if (player.takeDamage)
        {
            player.SwitchState(player.HurtingState);
            return;
        }
    }

    private void Climb(PlayerStateManager player)
    {
        if (player.isTouchingLadder)
        {
            // moveInput = player.inputActions.Player.Move.ReadValue<Vector2>();
            // player.rigidBody.gravityScale = 0;
            player.rigidBody.linearVelocity = new Vector2(player.rigidBody.linearVelocity.x, player.moveInput.y * climbSpeed);
        }
        else
        {
            // ResetGravityScale(player);
            player.SwitchState(player.IdlingState);
        }
    }

    // private void ResetGravityScale(PlayerStateManager player)
    // {
    //     player.rigidBody.gravityScale = previousGravityScale;
    // }

    private void PlayClimbSFX(PlayerStateManager player)
    {
        player.StopAudioSource();
        
        player.audioSource.clip = player.climbSFX;
        player.audioSource.loop = true;
        player.audioSource.Play();
    }
}
