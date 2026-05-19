using System;
using UnityEngine;

public class EnemyRunState : EnemyBaseState
{
    private static int RunHash = Animator.StringToHash("Run");
    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.animator.Play(RunHash);
        // PlayRunSFX(enemy);  
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        if (!enemy.isAlive)
        {
            enemy.SwitchState(enemy.DeadState);
            return;
        }

        if (!enemy.isTouchingWall)
        {
            Run(enemy);
            return;
        }
        
        Stop(enemy);
        Flip(enemy);
        enemy.SwitchState(enemy.IdlingState);
    }


    private void Run(EnemyStateManager enemy)
    {
        enemy.rigidBody.linearVelocity = new Vector2(enemy.facingDirection.x * enemy.moveSpeed, enemy.rigidBody.linearVelocity.y);
    }

    private void Stop(EnemyStateManager enemy)
    {
        enemy.rigidBody.linearVelocity = Vector2.zero;
    }

    private void Flip(EnemyStateManager enemy)
    {
        enemy.transform.localScale = new Vector2(enemy.facingDirection.x, 1f);
    }

    private void PlayRunSFX(EnemyStateManager enemy)
    {
        enemy.audioSource.Stop();

        enemy.audioSource.clip = enemy.runSFX;
        enemy.audioSource.loop = true;
        enemy.audioSource.Play();
    }
}
