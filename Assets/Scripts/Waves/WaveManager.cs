using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private GameObject tankEnemyPrefab;
    [SerializeField] private GameObject fastEnemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private float timeBetweenSpawns = 1f;

    private int currentWave = 0;
    private int totalWaves = 5;
    private bool isWaveInProgress = false;
    private int enemiesAlive = 0;

    public event System.Action<int> OnWaveChanged;
    public event System.Action OnWaveComplete;

    private void Start()
    {
        spawnPoint = FindObjectOfType<SpawnPoint>()?.transform;
        StartCoroutine(WaveLoop());
    }

    private IEnumerator WaveLoop()
    {
        yield return new WaitForSeconds(2f);

        for (currentWave = 1; currentWave <= totalWaves; currentWave++)
        {
            Debug.Log($"🌊 Wave {currentWave} starting!");
            OnWaveChanged?.Invoke(currentWave);

            isWaveInProgress = true;
            int enemiesToSpawn = 5 + (currentWave - 1) * 3;
            yield return StartCoroutine(SpawnWave(enemiesToSpawn, currentWave));

            yield return new WaitUntil(() => enemiesAlive == 0);
            isWaveInProgress = false;

            Debug.Log($"🌊 Wave {currentWave} complete!");
            OnWaveComplete?.Invoke();

            if (currentWave < totalWaves)
            {
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }

        Debug.Log("🎉 All waves defeated! VICTORY!");
        GameManager.Instance.EndGame(true);
    }

    private IEnumerator SpawnWave(int enemiesToSpawn, int waveNumber)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            GameObject prefabToUse = GetEnemyPrefabForWave(waveNumber, i);
            
            if (prefabToUse != null && spawnPoint != null)
            {
                GameObject enemy = Instantiate(prefabToUse, spawnPoint.position, Quaternion.identity);
                Enemy enemyComponent = enemy.GetComponent<Enemy>();
                
                if (enemyComponent != null)
                {
                    enemiesAlive++;
                    StartCoroutine(TrackEnemy(enemyComponent));
                }
            }

            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }

    private GameObject GetEnemyPrefabForWave(int waveNumber, int spawnIndex)
    {
        if (waveNumber <= 2)
        {
            return enemyPrefabs.Length > 0 ? enemyPrefabs[0] : null;
        }
        else if (waveNumber <= 3)
        {
            return (spawnIndex % 10 < 3 && fastEnemyPrefab != null) ? fastEnemyPrefab : (enemyPrefabs.Length > 0 ? enemyPrefabs[0] : null);
        }
        else if (waveNumber <= 4)
        {
            if (spawnIndex % 4 == 0 && tankEnemyPrefab != null) return tankEnemyPrefab;
            if (spawnIndex % 4 == 1 && fastEnemyPrefab != null) return fastEnemyPrefab;
            return enemyPrefabs.Length > 0 ? enemyPrefabs[0] : null;
        }
        else
        {
            if (spawnIndex % 10 < 3 && tankEnemyPrefab != null) return tankEnemyPrefab;
            if (spawnIndex % 10 < 6 && fastEnemyPrefab != null) return fastEnemyPrefab;
            return enemyPrefabs.Length > 0 ? enemyPrefabs[0] : null;
        }
    }

    private IEnumerator TrackEnemy(Enemy enemy)
    {
        yield return new WaitUntil(() => enemy == null || enemy.IsDead());
        enemiesAlive--;
    }

    public int GetCurrentWave() => currentWave;
    public int GetTotalWaves() => totalWaves;
    public bool IsWaveInProgress() => isWaveInProgress;
}
