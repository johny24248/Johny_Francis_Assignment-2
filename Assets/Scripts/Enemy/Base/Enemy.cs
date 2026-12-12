using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamageable
{
    [field: SerializeField] public float maxHealth { get; set; } = 100f;
    public float currentHealth { get; set; }
    public Rigidbody rb { get; private set; }
    public bool IsFacingRight { get; private set; } = true;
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

    public NavMeshAgent agent { get; private set; }

    [Header("Detection Settings")]
    [SerializeField] private float chaseRadius = 12f;
    [SerializeField] private float attackRadius = 3f; 
    private Transform playerTransform;

    private ObjectPool pool;
    private GameObject sourcePrefab;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        maxHealth = Data.maxHealth;

        StateMachine = new EnemyStateMachine();
        IdleState = new EnemyIdleState(this, StateMachine);
        ChaseState = new EnemyChaseState(this, StateMachine);
        AttackState = Data.enemyType == EnemyType.Ranged
            ? (EnemyState)new EnemyRangedAttackState(this, StateMachine)
            : new EnemyMeleeAttackState(this, StateMachine);
    }
    private void OnEnable()
    {
        isDead = false;
        currentHealth = maxHealth;
        if (agent.isOnNavMesh) { agent.isStopped = false; agent.ResetPath(); }

        if (StateMachine.CurrentEnemyState == null) StateMachine.Initialize(IdleState);
        else StateMachine.ChangeState(IdleState);
    }
    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
    }
    public void SetPool(ObjectPool objectPool, GameObject prefab)
    {
        pool = objectPool;
        sourcePrefab = prefab;
        if (ProjectilePool == null) ProjectilePool = objectPool;
    }
    private void Update()
    {
        if (StateMachine == null || StateMachine.CurrentEnemyState == null) return;

        if (playerTransform != null)
        {
            float dist = Vector3.Distance(transform.position, playerTransform.position);
            float attackRange = (Data != null) ? Data.attackRange : 2f;
            float chaseRange = (Data != null) ? Data.chaseRange : 15f; 

            IsWithinStrikingDistance = dist <= attackRange;
            IsChaseArea = dist <= chaseRange;
        }


        StateMachine.CurrentEnemyState.FrameUpdate();

        float currentSpeed = agent.velocity.magnitude;
        anim.SetFloat("Speed", currentSpeed, 0.1f, Time.deltaTime);

        if (agent.velocity.sqrMagnitude > 0.01f)
        {
            RotateTowardsMovement(agent.velocity);
        }
    }
    public void SetDestination(Vector3 targetPosition)
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(targetPosition);
        }
    }

    public void StopMoving()
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.velocity = Vector3.zero;
        }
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
        StopMoving();
        GameManager.Instance?.AddScore(scoreValue);

        if (pool != null && sourcePrefab != null) pool.ReturnPrefab(sourcePrefab, gameObject);
        else Destroy(gameObject);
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

    public enum AnimationTriggerType
    {
        EnemyDamaged,
       ShootProjectile,
    }
}
