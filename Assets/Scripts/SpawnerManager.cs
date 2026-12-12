using UnityEngine;
using UnityEngine.AI; // 1. Added for NavMesh
using System.Collections;

public class SpawnerManager : MonoBehaviour
{
    [SerializeField] private ObjectPool objectPool;
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject[] enemyPrefabs;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxEnemies = 5;
    [SerializeField] private float navMeshSearchRadius = 5f; 

    private void Start()
    {
        if (objectPool == null)
            objectPool = FindFirstObjectByType<ObjectPool>();

        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (GameManager.Instance == null)
                continue;

            if (GameManager.Instance.IsGameplayActive != true)
                continue;

            int currentEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;


            if (currentEnemies >= maxEnemies)
                continue;

            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0 || spawnPoints.Length == 0)
            return;

        GameObject enemyPrefab =
            enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        Transform spawnPoint =
            spawnPoints[Random.Range(0, spawnPoints.Length)];

        if (NavMesh.SamplePosition(spawnPoint.position, out NavMeshHit hit, navMeshSearchRadius, NavMesh.AllAreas))
        {
            GameObject spawnedEnemy = objectPool.GetPrefab(enemyPrefab, hit.position, spawnPoint.rotation);
            if(spawnedEnemy.TryGetComponent(out Enemy enemy))
            {
                enemy.SetPool(objectPool, enemyPrefab);
            }   
        }
        else
        {
            Debug.LogWarning($"Spawn point '{spawnPoint.name}' is too far from any baked NavMesh!");
        }
    }
}
