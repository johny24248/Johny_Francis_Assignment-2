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
        HandleHit(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision.collider);
    }

    private void HandleHit(Collider other)
    {
        if (hasHit) return;

        string shooterTag = targetTag == "Enemy" ? "Player" : "Enemy";
        if (other.CompareTag(shooterTag) || other.transform.root.CompareTag(shooterTag))
            return;

        if (other.isTrigger && !other.CompareTag(targetTag))
            return;

        if (other.CompareTag(targetTag) || other.transform.root.CompareTag(targetTag))
        {
            IDamageable target = other.GetComponentInParent<IDamageable>();
            if (target != null)
            {
                hasHit = true;
                target.Damage(damage);
                gameObject.SetActive(false);
                return;
            }
            else
            {
                Debug.LogWarning($"Hit '{other.name}' with tag '{targetTag}', but NO IDamageable found on it or its parents!");
            }
        }
        else
        {
            Debug.Log($"Projectile hit non-target: '{other.name}' | Tag: '{other.tag}' | Layer: '{LayerMask.LayerToName(other.gameObject.layer)}'");
        }

        if (!other.isTrigger)
        {
            gameObject.SetActive(false);
        }
    }
}
