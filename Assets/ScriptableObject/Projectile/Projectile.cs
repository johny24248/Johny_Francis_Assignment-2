using UnityEngine;
using UnityEngine.ParticleSystemJobs;
[CreateAssetMenu(fileName = "New Projectile", menuName = "Projectile")]
public class Projectile : ScriptableObject
{
    public string projectileName;
    public GameObject projectilePrefab;
    public int damage;
    public float fireRate;
    public float projectileSpeed;
    public ParticleSystem particlePrefab;
    public Transform muzzlePoint;
}
