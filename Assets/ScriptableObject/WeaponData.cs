using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon")]
public class WeaponData : ScriptableObject
{
    [Header("Weapon Settings")]
    public string weaponName;
    public GameObject weaponPrefab;
    public int animatorWeaponTypeID;
    public Projectile projectileData;
    public float meleeDamage = 20f;
    public float meleeRange = 1.5f;
    public float meleeRadius = 0.5f;
    [Header("Grenade Settings")]
    public float throwForce = 12f;
    public float upwardForce = 4f; 
    public float explosionDelay = 3f;
    public float explosionRadius = 5f;
    public float explosionDamage = 40f;
    public float explosionForce = 500f;
    public GameObject explosionEffect;
    public GameObject grenadePrefab;
}
