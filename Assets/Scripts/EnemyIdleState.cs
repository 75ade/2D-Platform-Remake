using UnityEngine;

public class EnemyIdleState : EnemyBaseState
{
    private static int IdleHash = Animator.StringToHash("Idle");
    private float idleTimer = 0f;
    public override void EnterState(EnemyStateManager enemy)
    {
        idleTimer = 0f;
        enemy.animator.Play(IdleHash);
        enemy.audioSource.Stop();
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        idleTimer += Time.deltaTime;

        if (!enemy.isAlive)
        {
            enemy.SwitchState(enemy.DeadState);
            return;
        }

        if (idleTimer >= enemy.idleDuration)
        {
            enemy.SwitchState(enemy.RunningState);
            return;
        }

        
    }
}
