using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[System.Serializable]
public class EnemyType
{
    public string name;
    public GameObject prefab;
    public int cost;
}

public class WaveSpawner : MonoBehaviour
{
    public EnemyType[] availableEnemies;
    public Transform spawnPoint;
    public float timeBetweenEnemies = 0.33f;
    
    public int maxEnemiesPerWave = 50;

    private List<GameObject> waveQueue = new List<GameObject>();
    public List<GameObject> playerWaveQueue = new List<GameObject>();

    private Dictionary<GameObject, IObjectPool<GameObject>> enemyPools = new Dictionary<GameObject, IObjectPool<GameObject>>();

    private IObjectPool<GameObject> GetPool(GameObject prefab)
    {
        if (!enemyPools.ContainsKey(prefab))
        {
            enemyPools[prefab] = new ObjectPool<GameObject>(
                () => 
                {
                    GameObject obj = Instantiate(prefab);
                    EnemyPoolRef poolRef = obj.AddComponent<EnemyPoolRef>();
                    poolRef.pool = enemyPools[prefab];
                    return obj;
                },
                obj => obj.SetActive(true),
                obj => { }, 
                obj => Destroy(obj),
                false, 10, maxEnemiesPerWave
            );
        }
        return enemyPools[prefab];
    }

    public void AddEnemyToPlayerWave(GameObject enemyPrefab)
    {
        if (playerWaveQueue.Count < maxEnemiesPerWave)
        {
            playerWaveQueue.Add(enemyPrefab);
        }
    }

    public void StartSpawning()
    {
        if (GameSettings.isVsPlayer)
        {
            waveQueue = new List<GameObject>(playerWaveQueue);
            playerWaveQueue.Clear();
        }
        else
        {
            GenerateWaveAI();
        }
        
        StartCoroutine(SpawnWave());
    }

    void GenerateWaveAI()
    {
        int currentBudget = GameManager.Instance.attackerBudget;
        waveQueue.Clear();

        int minCost = int.MaxValue;
        foreach (EnemyType enemy in availableEnemies)
        {
            if (enemy.cost < minCost) minCost = enemy.cost;
        }

        while (currentBudget >= minCost && waveQueue.Count < maxEnemiesPerWave)
        {
            int randomIndex = Random.Range(0, availableEnemies.Length);
            EnemyType selectedEnemy = availableEnemies[randomIndex];

            if (currentBudget >= selectedEnemy.cost)
            {
                waveQueue.Add(selectedEnemy.prefab);
                currentBudget -= selectedEnemy.cost;
            }
        }
    }

    IEnumerator SpawnWave()
    {
        yield return new WaitForSeconds(1f); 

        foreach (GameObject enemyPrefab in waveQueue)
        {
            GameObject enemyObj = GetPool(enemyPrefab).Get();
            enemyObj.transform.position = spawnPoint.position;
            enemyObj.transform.rotation = spawnPoint.rotation;

            GameManager.Instance.EnemySpawned();
            yield return new WaitForSeconds(timeBetweenEnemies);
        }

        GameManager.Instance.isSpawningFinished = true;
        GameManager.Instance.CheckRoundEnd();
    }
}

public class EnemyPoolRef : MonoBehaviour
{
    public IObjectPool<GameObject> pool;
    private bool isQuitting = false;

    void OnApplicationQuit()
    {
        isQuitting = true;
    }

    void OnDisable()
    {
        if (!isQuitting && pool != null && gameObject.scene.isLoaded)
        {
            pool.Release(gameObject);
        }
    }
}