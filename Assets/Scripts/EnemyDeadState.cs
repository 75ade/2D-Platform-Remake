public class EnemyDeadState : EnemyBaseState
{
    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.audioSource.Stop();
        enemy.enemyController.Despawn();
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        
    }
}
