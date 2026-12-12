using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EnemyIdleState : EnemyState
{
    private Vector3 targetPos;

    public EnemyIdleState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        base.EnterState();
        enemy.anim.SetBool("IsWalking", true);
        SetNewRandomDestination();
    }

    public override void ExitState()
    {
        base.ExitState();
        enemy.anim.SetBool("IsWalking", false);
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        if (enemy.IsWithinStrikingDistance)
        {
            enemyStateMachine.ChangeState(enemy.AttackState);
            return;
        }
        else if (enemy.IsChaseArea)
        {
            enemyStateMachine.ChangeState(enemy.ChaseState);
            return;
        }

        if (!enemy.agent.pathPending && enemy.agent.remainingDistance <= enemy.agent.stoppingDistance)
        {
            SetNewRandomDestination();
        }
    }

    private void SetNewRandomDestination()
    {
        Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * enemy.RandomMovementRange;
        Vector3 randomPoint = enemy.transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);

        if (UnityEngine.AI.NavMesh.SamplePosition(randomPoint, out UnityEngine.AI.NavMeshHit hit, enemy.RandomMovementRange, UnityEngine.AI.NavMesh.AllAreas))
        {
            targetPos = hit.position;
            enemy.SetDestination(targetPos);
        }
    }
}
