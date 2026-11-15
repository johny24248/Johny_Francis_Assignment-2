using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ObjectPool : MonoBehaviour
{
    private Dictionary<Projectile, Queue<GameObject>> pools = new Dictionary<Projectile, Queue<GameObject>>();
    [SerializeField] private Transform spawnPoint;

    public GameObject GetObject(Projectile proj)
    {
        if (!pools.ContainsKey(proj))
        {
            pools[proj] = new Queue<GameObject>();
        }

        if (pools[proj].Count > 0)
        {
            GameObject obj = pools[proj].Dequeue();
            obj.SetActive(true);
            return obj;
        }

        return Instantiate(proj.projectilePrefab);
    }

    public void ReturnObject(Projectile proj, GameObject obj)
    {
        obj.SetActive(false);
        if (!pools.ContainsKey(proj))
        {
            pools[proj] = new Queue<GameObject>();
        }
        pools[proj].Enqueue(obj);
    }

    //public void Shoot(Projectile projToShoot, Vector3 spawnPosition, Vector3 direction)
    //{
    //    if (projToShoot == null || projToShoot.projectilePrefab == null) return;

    //    GameObject spawned = GetObject(projToShoot);
    //    spawned.transform.position = spawnPosition;


    //    spawned.transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);

    //    if (spawned.TryGetComponent<Rigidbody>(out Rigidbody rb))
    //    {
    //        rb.linearVelocity = Vector3.zero;
    //        rb.angularVelocity = Vector3.zero;
    //        rb.freezeRotation = true;
    //        rb.linearVelocity = direction.normalized * projToShoot.projectileSpeed;
    //    }

    //    StartCoroutine(DeactivateProjectile(projToShoot, spawned));
    //}
    // 1. Keep this exact signature (0 parameters) so the Player's Animation Event works
    // 1. Player calls this (targets "Enemy")
    public void Shoot()
    {
        //Projectile projToShoot = PlayerAttack.CurrentProjectile;
        //if (projToShoot == null || projToShoot.projectilePrefab == null) return;

        //Transform origin = spawnPoint != null ? spawnPoint : transform;
        //ShootInDirection(projToShoot, origin.position, origin.forward, "Enemy");
        Debug.Log("SHOOT EVENT RECEIVED!");

        Projectile projToShoot = PlayerAttack.CurrentProjectile;

        if (projToShoot == null || projToShoot.projectilePrefab == null)
        {
            Debug.LogError("Projectile or prefab is NULL!");
            return;
        }

        Transform origin = spawnPoint != null ? spawnPoint : transform;

        ShootInDirection(projToShoot, origin.position, origin.forward, "Enemy");
    }

    // 2. Enemy calls this (targets "Player")
    public void ShootInDirection(Projectile projToShoot, Vector3 spawnPosition, Vector3 direction, string targetTag = "Player")
    {
        if (projToShoot == null || projToShoot.projectilePrefab == null) return;

        GameObject spawned = GetObject(projToShoot);
        spawned.transform.position = spawnPosition;
        spawned.transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);

        // Configure the shared bullet prefab with the right damage and target tag
        if (spawned.TryGetComponent<ProjectileHit>(out ProjectileHit hitScript))
        {
            hitScript.Setup(projToShoot, targetTag);
        }

        if (spawned.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.freezeRotation = true;
            rb.linearVelocity = direction.normalized * projToShoot.projectileSpeed;
        }

        StartCoroutine(DeactivateProjectile(projToShoot, spawned));
    }


    private IEnumerator DeactivateProjectile(Projectile proj, GameObject obj)
    {
        yield return new WaitForSeconds(2f);
        ReturnObject(proj, obj);
    }
}
