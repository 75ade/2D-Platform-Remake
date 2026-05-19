using System;
using UnityEngine;

public class PlayerAttackState : PlayerBaseState
{   
    private static int AttackHash = Animator.StringToHash("Attack");
    public override void EnterState(PlayerStateManager player)
    {
        player.StopAudioSource();
        player.animator.Play(AttackHash);   // Done
        player.arrowSpawner.SpawnArrow(player.facingDirection.x, player.bow.transform.position);
    }
    
    public override void UpdateState(PlayerStateManager player)
    {   
        // Remain idle after shooting
        if (player.IsGrounded() && player.moveInput == Vector2.zero)
        {
            player.SwitchState(player.IdlingState);
            return;
        }

        // Move after shooting
        if (player.IsGrounded() && player.moveInput.x != 0)
        {
            player.SwitchState(player.RunningState);
            return;
        }

        // Jump after shooting
        if (player.isJumpPressed)
        {
            player.SwitchState(player.JumpingState);
            return;
        }
        
        // Climb after shooting
        if (player.isTouchingLadder && player.moveInput.y != 0)
        {
            player.SwitchState(player.ClimbingState);
            return;
        }

        // Take damage after shooting
        if (player.takeDamage)
        {
            player.SwitchState(player.HurtingState);
            return;
        }
    }

    // private void PlayAttackSFX(PlayerStateManager player)
    // {
    //     player.StopAudioSource();
    //     player.audioSource.PlayOneShot(player.attackSFX);
    // }
}
