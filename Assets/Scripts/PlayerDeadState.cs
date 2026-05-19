using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeadState : PlayerBaseState
{
    private static int DeathHash = Animator.StringToHash("Death");
    private float deathTimer;
    public override void EnterState(PlayerStateManager player)
    {
        deathTimer = 0f;
        player.animator.Play(DeathHash);

        PlayDeadSFX(player);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        if (deathTimer >= 1.5f)
        {
            player.DisablePlayer();
            SceneManager.LoadScene("Gameover");
        }
        else
        {
            deathTimer += Time.deltaTime;
        }
    }

    private void PlayDeadSFX(PlayerStateManager player)
    {
        player.StopAudioSource();
        player.audioSource.PlayOneShot(player.deadSFX);
    }
}
