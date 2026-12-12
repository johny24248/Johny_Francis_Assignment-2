using UnityEngine;

public class EnemyChaseState : EnemyState
{
    private Transform playerTransform;
    private float defaultChaseSpeed = 4f;

    public EnemyChaseState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    public override void EnterState()
    {
        base.EnterState();
        enemy.agent.speed = (enemy.Data != null && enemy.Data.moveSpeed > 0) ? enemy.Data.moveSpeed : defaultChaseSpeed;
        enemy.anim.SetBool("IsChasing", true);
    }

    public override void ExitState()
    {
        base.ExitState();
        enemy.anim.SetBool("IsChasing", false);
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        if (playerTransform == null) return;

        if (enemy.IsWithinStrikingDistance)
        {
            enemy.StopMoving();
            enemy.StateMachine.ChangeState(enemy.AttackState);
            return;
        }

        if (!enemy.IsChaseArea)
        {
            enemy.StateMachine.ChangeState(enemy.IdleState);
            return;
        }

        enemy.SetDestination(playerTransform.position);
    }
}


