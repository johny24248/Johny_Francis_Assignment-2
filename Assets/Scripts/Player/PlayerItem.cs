using UnityEngine;
using System;

public class PlayerItem : MonoBehaviour
{
    [SerializeField] private WeaponData weaponData;

    public static event Action<WeaponData> OnItemCollected;

    public void SetWeaponData(WeaponData data)
    {
        weaponData = data;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        if (weaponData == null)
            return;

        OnItemCollected?.Invoke(weaponData);
        Destroy(gameObject);
    }
}