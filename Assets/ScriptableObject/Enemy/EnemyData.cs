using UnityEngine;

public enum EnemyType { Melee, Ranged}

[CreateAssetMenu(fileName ="New Enemy Data", menuName ="Enemies/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("General Stats")]
    public string enemyName;
    public EnemyType enemyType;
    public float maxHealth;

    [Header("Combat")]
    public float attackRange;
    public float timeBetweenAttacks;
    public float meleeDamage;
    public float meleeHitRadius;
    public Projectile projectile; 
    public float moveSpeed;
    public float chaseRange;
}
