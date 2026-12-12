using UnityEngine;

public class Grenade : MonoBehaviour
{
    private WeaponData weaponData;
    private bool hasExploded = false;

    public void SetWeaponData(WeaponData data)
    {
        weaponData = data;
        Invoke(nameof(Explode), weaponData.explosionDelay); 
    }

    private void Explode()
    {
        if (hasExploded || weaponData == null) return;
        hasExploded = true;

        if (weaponData.explosionEffect != null)
        {
            GameObject vfx = Instantiate(weaponData.explosionEffect, transform.position, Quaternion.identity);
            Destroy(vfx, 10f);
        }

        foreach (Collider hit in Physics.OverlapSphere(transform.position, weaponData.explosionRadius))
        {
            if (hit.TryGetComponent(out Rigidbody rb))
                rb.AddExplosionForce(weaponData.explosionForce, transform.position, weaponData.explosionRadius);

            if (hit.transform.root.TryGetComponent(out Enemy enemy))
                enemy.Damage(weaponData.explosionDamage);
        }

        Destroy(gameObject);
    }
}
