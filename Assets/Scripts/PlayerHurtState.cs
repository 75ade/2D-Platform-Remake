using UnityEngine;

public class PlayerHurtState : PlayerBaseState
{
    private float invincibleTimer = 0f;
    public override void EnterState(PlayerStateManager player)
    {
        invincibleTimer = 0;
        GameManager.Instance.LoseHealth();
        player.rigidBody.linearVelocity = player.deathKick;
        player.takeDamage = false;

        PlayHurtSFX(player);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        // Switch to dead state if out of health
        if (GameManager.Instance.currentHealth == 0)
        {
            player.SwitchState(player.DeadState);
            return;
        }

        if (invincibleTimer < player.invincibleTime)
        {
            invincibleTimer += Time.deltaTime;
            return;
        }

        // Remain idle after taking damage
        if (player.moveInput == Vector2.zero)
        {
            player.SwitchState(player.IdlingState);
            return;
        }

        // Run after taking damage
        if (player.moveInput.x != 0)
        {
            player.SwitchState(player.RunningState);
            return;
        }

        // Jump after taking damage
        if (player.isJumpPressed)
        {
            player.SwitchState(player.JumpingState);
            return;
        }

        // Climb ladder after taking damage
        if (player.isTouchingLadder && player.moveInput.y != 0)
        {
            player.SwitchState(player.ClimbingState);
            return;
        }

        // Attack after taking damage
        if (player.isAttackPressed)
        {
            player.SwitchState(player.AttackingState);
            return;
        }
    }

    private void PlayHurtSFX(PlayerStateManager player)
    {
        player.StopAudioSource();
        player.audioSource.PlayOneShot(player.hurtSFX);
    }

}
