using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

public class ObjectPool : MonoBehaviour
{
    private Dictionary<Projectile, Queue<GameObject>> pools = new Dictionary<Projectile, Queue<GameObject>>();

    // New pool dictionary for muzzle flash particle systems
    private Dictionary<ParticleSystem, Queue<ParticleSystem>> particlePools = new Dictionary<ParticleSystem, Queue<ParticleSystem>>();
    private Dictionary<GameObject, Queue<GameObject>> prefabPools = new Dictionary<GameObject, Queue<GameObject>>();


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

    public GameObject GetPrefab(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if(!prefabPools.ContainsKey(prefab))
            prefabPools[prefab] = new Queue<GameObject>();

        GameObject obj;
        if (prefabPools[prefab].Count>0)
        {
            obj = prefabPools[prefab].Dequeue();
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
        }
        else
        {
            obj = Instantiate(prefab, position, rotation);
        }

        return obj;
    }

    public void ReturnPrefab(GameObject prefab, GameObject instance)
    {
        instance.SetActive(false);
        if (!prefabPools.ContainsKey(prefab))
            prefabPools[prefab] = new Queue<GameObject>();

        prefabPools[prefab].Enqueue(instance);
    }

    private ParticleSystem GetParticle(ParticleSystem prefab)
    {
        if (!particlePools.ContainsKey(prefab))
        {
            particlePools[prefab] = new Queue<ParticleSystem>();
        }

        if (particlePools[prefab].Count > 0)
        {
            ParticleSystem ps = particlePools[prefab].Dequeue();
            ps.gameObject.SetActive(true);
            return ps;
        }

        return Instantiate(prefab);
    }

    private void ReturnParticle(ParticleSystem prefab, ParticleSystem instance)
    {
        instance.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        instance.transform.SetParent(null);
        instance.gameObject.SetActive(false);

        if (!particlePools.ContainsKey(prefab))
        {
            particlePools[prefab] = new Queue<ParticleSystem>();
        }

        particlePools[prefab].Enqueue(instance);
    }

    public void Shoot()
    {
        Projectile projToShoot = PlayerAttack.CurrentProjectile;
        if (projToShoot == null || projToShoot.projectilePrefab == null)
        {
            Debug.LogError("Projectile or prefab is NULL!");
            return;
        }

        Transform origin = PlayerAttack.CurrentMuzzlePoint != null
            ? PlayerAttack.CurrentMuzzlePoint
            : (spawnPoint != null ? spawnPoint : transform);

        Vector3 aimDirection = PlayerAttack.GetPlayerShootDirection(origin.position);

        ShootInDirection(projToShoot, origin.position, aimDirection, "Enemy", origin);
    }

    public void ShootInDirection(Projectile projToShoot, Vector3 spawnPosition, Vector3 direction, string targetTag = "Player", Transform muzzleTransform = null)
    {
        if (projToShoot == null || projToShoot.projectilePrefab == null) return;

        if (projToShoot.particlePrefab != null)
        {
            PlayMuzzleFlash(projToShoot.particlePrefab, spawnPosition, direction, muzzleTransform);
        }

        GameObject spawned = GetObject(projToShoot);
        spawned.transform.position = spawnPosition;
        spawned.transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);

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

    private void PlayMuzzleFlash(ParticleSystem prefab, Vector3 position, Vector3 direction, Transform parentTransform)
    {
        ParticleSystem flash = GetParticle(prefab);

        if (parentTransform != null)
        {
            flash.transform.SetParent(parentTransform);
            flash.transform.localPosition = Vector3.zero;
            flash.transform.localRotation = Quaternion.identity;
        }
        else
        {
            flash.transform.SetParent(null);
            flash.transform.position = position;
            flash.transform.rotation = Quaternion.LookRotation(direction);
        }

        flash.Play();
        StartCoroutine(DeactivateParticle(prefab, flash));
    }

    private IEnumerator DeactivateParticle(ParticleSystem prefab, ParticleSystem instance)
    {
        // Wait for the main particle duration + max lifetime to finish before pooling
        var main = instance.main;
        float totalDuration = main.duration + main.startLifetime.constantMax;
        yield return new WaitForSeconds(totalDuration);

        ReturnParticle(prefab, instance);
    }

    private IEnumerator DeactivateProjectile(Projectile proj, GameObject obj)
    {
        yield return new WaitForSeconds(2f);
        ReturnObject(proj, obj);
    }
}
