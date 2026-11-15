using UnityEngine;

public class ProjectileHit : MonoBehaviour
{
    private float damage;
    private string targetTag;
    private bool hasHit; 

    public void Setup(Projectile projData, string targetTagToHit)
    {
        damage = projData != null ? projData.damage : 10f;
        targetTag = targetTagToHit;
        hasHit = false; 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit || other.isTrigger) return;

        string shooterTag = targetTag == "Enemy" ? "Player" : "Enemy";
        if (other.CompareTag(shooterTag)) return;

        if (other.CompareTag(targetTag))
        {
            if (other.TryGetComponent<IDamageable>(out IDamageable target))
            {
                hasHit = true; 
                target.Damage(damage);
            }
        }

        gameObject.SetActive(false);
    }
}
