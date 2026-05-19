using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    private static int IdlingHash = Animator.StringToHash("Idle");
    // private bool isMoving;

    // private Vector2 moveInput;
    // private bool isJumpPressed = false;

    public override void EnterState(PlayerStateManager player)
    {
        player.audioSource.Stop();
        player.animator.Play(IdlingHash);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        // Move while idling
        // moveInput = player.inputActions.Player.Move.ReadValue<Vector2>();
        if (player.moveInput.x != 0)
        {
            player.SwitchState(player.RunningState);
            return;
        }

        // Jump while idling
        // isJumpPressed = player.inputActions.Player.Jump.IsPressed();
        if (player.isJumpPressed && player.IsGrounded() && !player.isTouchingLadder)
        {
            player.SwitchState(player.JumpingState);
            return;
        }

        // Collide with ladder while idling
        if (player.isTouchingLadder && player.moveInput.y != 0)
        {
            player.SwitchState(player.ClimbingState);
            return;
        }

        // Attack while idling
        if (player.isAttackPressed)
        {
            player.SwitchState(player.AttackingState);
            return;
        }

        // Take damage while idling
        if (player.takeDamage)
        {
            player.SwitchState(player.HurtingState);
            return;
        }
    }
}
