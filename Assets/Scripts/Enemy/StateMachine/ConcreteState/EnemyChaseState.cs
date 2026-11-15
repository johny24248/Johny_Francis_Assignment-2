using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyChaseState : EnemyState
{
    private Transform playerTransform;
    private float movementSpeed = 1.75f;
    public EnemyChaseState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public override void AnimationTriggerEvent(Enemy.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);
    }

    public override void EnterState()
    {
        base.EnterState();
        Debug.Log("Im chase state");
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

        // Calculate flat direction toward the player
        Vector3 direction = playerTransform.position - enemy.transform.position;
        direction.y = 0f;

        // Move and smoothly rotate toward the player
        enemy.MoveEnemy(direction.normalized * movementSpeed);

        // Switch to AttackState if within striking distance
        if (enemy.IsWithinStrikingDistance)
        {
            enemy.StateMachine.ChangeState(enemy.AttackState);
        }
        // Switch back to IdleState if player escapes the chase area
        else if (!enemy.IsChaseArea)
        {
            enemy.StateMachine.ChangeState(enemy.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}


