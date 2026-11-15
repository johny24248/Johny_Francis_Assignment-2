using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable, IEnemyMovable, ITriggerCheckable
{
    [field: SerializeField] public float maxHealth { get; set; } = 100f;
    public float currentHealth { get; set; }
    public Rigidbody rb { get; set; }
    public bool IsFacingRight { get; set; } = true;
    #region StateMachine variables
    public EnemyStateMachine StateMachine { get; set; }
    public EnemyIdleState IdleState { get; set; }
    public EnemyChaseState ChaseState { get; set; }
    public EnemyState AttackState { get; set; }
    public bool IsChaseArea { get; set; }
    public bool IsWithinStrikingDistance { get; set; }
    #endregion
    #region Idle State Variables
    public float RandomMovementRange = 5f;
    public float RandomMovementSpeed = 2f;
    #endregion
    [field: SerializeField] public EnemyData Data { get; private set; }
    [field: SerializeField] public ObjectPool ProjectilePool { get; private set; }
    [field: SerializeField] public Transform FirePoint { get; private set; }
    [field: SerializeField] public Transform MeleeAttackPoint { get; private set; }
    [field: SerializeField] public LayerMask PlayerLayer { get; private set; }

    [SerializeField] private int scoreValue = 10;
    private bool isDead = false;

    public Animator anim { get; private set; }
private void Awake()
{
    StateMachine = new EnemyStateMachine();
    IdleState = new EnemyIdleState(this, StateMachine);
    ChaseState = new EnemyChaseState(this, StateMachine);
        if (Data.enemyType == EnemyType.Ranged)
        {
            AttackState = new EnemyRangedAttackState(this, StateMachine);
        }
        else
        {
            AttackState = new EnemyMeleeAttackState(this, StateMachine);
        }
    }

    private void Start()
    {
        maxHealth = Data.maxHealth;
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        StateMachine.Initialize(IdleState);
    }
    private void Update()
    {
        if (StateMachine == null || StateMachine.CurrentEnemyState == null) return;
        StateMachine.CurrentEnemyState.FrameUpdate();
        float currentSpeed = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;
        anim.SetFloat("Speed", currentSpeed, 0.1f, Time.deltaTime);
    }

    private void FixedUpdate()
    {
        if (StateMachine == null || StateMachine.CurrentEnemyState == null) return;
        StateMachine.CurrentEnemyState.PhysicsUpdate();
    }

    public void Damage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Enemy Health: " + currentHealth + " / " + maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        GameManager.Instance?.AddScore(scoreValue);

        Destroy(gameObject);
    }

    public void MoveEnemy(Vector3 velocity)
    {
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
        RotateTowardsMovement(velocity);
    }
    public void RotateTowardsMovement(Vector3 velocity)
    {
        Vector3 flatDirection = new Vector3(velocity.x, 0f, velocity.z);
        if (flatDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }
    public void AnimationTriggerEvent(AnimationTriggerType triggerType)
    {
        StateMachine.CurrentEnemyState.AnimationTriggerEvent(triggerType);
    }

    public void SetChaseArea(bool isChaseArea)
    {
        IsChaseArea = isChaseArea;
    }

    public void SetStrikingDistanceBool(bool isWithinStrikingDistance)
    {
        IsWithinStrikingDistance = isWithinStrikingDistance;
    }

    void IEnemyMovable.RotateTowardsMovement(Vector3 velocity)
    {
                Vector3 flatDirection = new Vector3(velocity.x, 0f, velocity.z);
        if (flatDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
        RotateTowardsMovement(velocity);
    }

    public enum AnimationTriggerType
    {
        EnemyDamaged,
       ShootProjectile,
    }
}
