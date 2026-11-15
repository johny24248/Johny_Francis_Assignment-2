using UnityEngine;

public class EnemyMeleeAttackState : EnemyState
{
    private Transform playerTransform;
    private float timer;

    public EnemyMeleeAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public override void EnterState()
    {
        base.EnterState();
        enemy.MoveEnemy(Vector3.zero);
        // Set timer to max so the first swing starts immediately upon entering range
        timer = enemy.Data != null ? enemy.Data.timeBetweenAttacks : 2f;
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();
        enemy.MoveEnemy(Vector3.zero);

        // Smoothly rotate toward the player
        Vector3 lookDir = playerTransform.position - enemy.transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.01f)
        {
            enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 10f);
        }

        float attackCooldown = enemy.Data != null ? enemy.Data.timeBetweenAttacks : 2f;

        // Only trigger the animation here—damage happens in AnimationTriggerEvent
        if (timer >= attackCooldown)
        {
            timer = 0f;
            enemy.anim.SetTrigger("Attack");
        }

        float maxRange = enemy.Data != null ? enemy.Data.attackRange : 2f;
        if (Vector3.Distance(playerTransform.position, enemy.transform.position) > maxRange)
        {
            enemy.StateMachine.ChangeState(enemy.ChaseState);
        }

        timer += Time.deltaTime;
    }

    // Runs ONCE per swing when the Animation Event fires
    public override void AnimationTriggerEvent(Enemy.AnimationTriggerType triggerType)
    {
        base.AnimationTriggerEvent(triggerType);

        if (triggerType == Enemy.AnimationTriggerType.EnemyDamaged)
        {
            PerformMeleeAttack();
        }
    }


    private void PerformMeleeAttack()
    {
        Vector3 hitOrigin = enemy.MeleeAttackPoint.position;

        Collider[] hits = Physics.OverlapSphere(
            hitOrigin,
            enemy.Data.meleeHitRadius
        );

        foreach (Collider hit in hits)
        {
            // Ignore the enemy's own colliders
            if (hit.transform.root == enemy.transform.root)
                continue;

            IDamageable target = hit.GetComponentInParent<IDamageable>();

            if (target != null)
            {
                Debug.Log("Damaging: " + hit.name);
                target.Damage(enemy.Data.meleeDamage);
            }
        }
    }

}
