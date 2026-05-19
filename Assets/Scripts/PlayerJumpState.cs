using UnityEngine;

public class PlayerJumpState : PlayerBaseState
{
    // private Vector2 moveInput;

    public override void EnterState(PlayerStateManager player)
    {
        player.rigidBody.linearVelocity = new Vector2(0f, player.jumpSpeed);

        PlayJumpSFX(player);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        // moveInput = player.inputActions.Player.Move.ReadValue<Vector2>();

        player.rigidBody.linearVelocity = new Vector2(player.moveInput.x * player.moveSpeed, player.rigidBody.linearVelocity.y);

        // if (player.IsGrounded())
        // {
        //     if (player.moveInput == Vector2.zero)   player.SwitchState(player.IdlingState);
        //     else player.SwitchState(player.RunningState);
        //     return;
        // }

        // Run while jumping
        if (player.IsGrounded() && player.moveInput.x != 0)
        {
            player.SwitchState(player.RunningState);
            return;
        }

        // Remain idle while jumping
        if (player.IsGrounded() && player.moveInput == Vector2.zero)
        {
            player.SwitchState(player.IdlingState);
            return;
        }

        // Collide with ladder with jumping
        if (player.isTouchingLadder && player.moveInput.y != 0)
        {
            player.SwitchState(player.ClimbingState);
            return;
        }

        // Attack while jumping
        if (player.isAttackPressed)
        {
            player.SwitchState(player.AttackingState);
            return;
        }

        // Take damage while jumping
        if (player.takeDamage)
        {
            player.SwitchState(player.HurtingState);
            return;
        }
    }

    private void PlayJumpSFX(PlayerStateManager player)
    {
        player.StopAudioSource();
        player.audioSource.PlayOneShot(player.jumpSFX);
    }
}
