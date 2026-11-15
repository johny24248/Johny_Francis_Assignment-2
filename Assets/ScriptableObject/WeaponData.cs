using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public GameObject weaponPrefab;
    public int animatorWeaponTypeID;
    public Projectile projectileData;
    public float meleeDamage = 20f;
    public float meleeRange = 1.5f;
    public float meleeRadius = 0.5f;
}
