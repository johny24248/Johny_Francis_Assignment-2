using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyIdleState : EnemyState
{
    private Vector3 targetPos;
    private Vector3 direction;
    public EnemyIdleState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
    }

    public override void AnimationTriggerEvent(Enemy.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }

    public override void EnterState()
    {
        base.EnterState();
        enemy.anim.SetBool("IsWalking", true);
        targetPos = GetRandomPointInCircle();
    }

    public override void ExitState()
    {
        base.ExitState();
        enemy.anim.SetBool("IsWalking", false);
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        if(enemy.IsChaseArea)
        {
            enemyStateMachine.ChangeState(enemy.ChaseState);
        }
        else if (enemy.IsWithinStrikingDistance)
        {
            enemyStateMachine.ChangeState(enemy.AttackState);
        }

        direction = (targetPos - enemy.transform.position).normalized;
        enemy.MoveEnemy(direction*enemy.RandomMovementSpeed);

        if((enemy.transform.position - targetPos).sqrMagnitude < 0.01f)
        {
            targetPos = GetRandomPointInCircle();
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
    private Vector3 GetRandomPointInCircle()
    {
        Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * enemy.RandomMovementRange;
        return enemy.transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
    }

}
