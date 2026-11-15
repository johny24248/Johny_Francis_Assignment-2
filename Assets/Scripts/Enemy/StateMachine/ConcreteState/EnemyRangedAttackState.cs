using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRangedAttackState : EnemyState
{
    private Transform playerTransform;
    private float timer;
    private float timeBetweenAttacks = 2f;
    private float exitTime;
    private float timeTillExit;
    private float distanceToCountExit = 3f;
    private float aimRotationOffset = 35f;
    public EnemyRangedAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public override void EnterState()
    {
        base.EnterState();
        enemy.MoveEnemy(Vector3.zero); 
        enemy.anim.SetTrigger("Attack");
    }

    public override void ExitState()
    {
        base.ExitState();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        enemy.MoveEnemy(Vector3.zero);
        FacePlayer();

        float attackCooldown = enemy.Data != null ? enemy.Data.timeBetweenAttacks : timeBetweenAttacks;

        if (timer >= attackCooldown)
        {
            timer = 0f;
            enemy.anim.SetTrigger("Attack");
        }

        float maxRange = enemy.Data != null ? enemy.Data.attackRange : distanceToCountExit;

        if (Vector3.Distance(playerTransform.position, enemy.transform.position) > maxRange)
        {
            exitTime += Time.deltaTime;

            if (exitTime > attackCooldown)
            {
                enemy.StateMachine.ChangeState(enemy.ChaseState);
            }
        }
        else
        {
            exitTime = 0f;
        }

        timer += Time.deltaTime;
    }

    public override void AnimationTriggerEvent(Enemy.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);

        if (triggerType == Enemy.AnimationTriggerType.ShootProjectile)
        {
            FireProjectile();
        }
    }

    private void FireProjectile()
    {
        if (enemy.Data == null || enemy.Data.projectile == null || enemy.ProjectilePool == null) return;

        Vector3 spawnPos = enemy.FirePoint != null
            ? enemy.FirePoint.position
            : enemy.transform.position + enemy.transform.forward + Vector3.up;

        Vector3 targetPos = playerTransform.position + Vector3.up;
        Vector3 dir = (targetPos - spawnPos).normalized;

        enemy.ProjectilePool.ShootInDirection(enemy.Data.projectile, spawnPos, dir);
    }

    private void FacePlayer()
    {
        Vector3 lookDir = playerTransform.position - enemy.transform.position;
        lookDir.y = 0f;

        if (lookDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir) * Quaternion.Euler(0f, aimRotationOffset, 0f);
            enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, targetRot, Time.deltaTime * 10f);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}