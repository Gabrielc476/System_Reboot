using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[System.Serializable]
public class WaveConfig
{
    public string waveName;
    public float timeToStart;
    public float spawnInterval;
    public GameObject[] allowedEnemies;
}

public class EnemySpawner : MonoBehaviour
{
    // --- ADICIONE ESTE BLOCO DE VOLTA AQUI ---
    
    [Header("Configurações de Waves")]
    public WaveConfig[] waves;
    private int currentWaveIndex = 0;

    public float statIncreasePerMinute = 0.5f;
    public float spawnRateIncreasePerMinute = 0.2f;

    public float spawnMargin = 2f;
    [Range(0f, 1f)] public float directionalBias = 0.6f;

    private Camera mainCamera;
    private float gameTimer = 0f;
    private float spawnTimer = 0f;

    // Rastreamento guardado localmente (só atualizado se houver jogadores)
    private Vector3 lastKnownPlayerPos;
    private Vector3 currentPlayerVelocity;

    private Dictionary<GameObject, ObjectPool<GameObject>> enemyPools = new Dictionary<GameObject, ObjectPool<GameObject>>();

    void Start()
    {
        mainCamera = Camera.main;

        foreach (var wave in waves)
        {
            foreach (var prefab in wave.allowedEnemies)
            {
                if (!enemyPools.ContainsKey(prefab))
                {
                    enemyPools.Add(prefab, CreatePoolForPrefab(prefab));
                }
            }
        }
    }

    void Update()
    {
        // TRAVA: Se não houver jogadores vivos no mundo inteiro, congela o spawn
        if (GameManager.Instance == null || GameManager.Instance.activePlayers.Count == 0) return;

        gameTimer += Time.deltaTime;

        // O Spawner pega o primeiro jogador vivo como âncora para ler a direção
        Transform anchorPlayer = GameManager.Instance.activePlayers[0];
        currentPlayerVelocity = (anchorPlayer.position - lastKnownPlayerPos).normalized;
        lastKnownPlayerPos = anchorPlayer.position;

        if (currentWaveIndex < waves.Length - 1 && gameTimer >= waves[currentWaveIndex + 1].timeToStart)
        {
            currentWaveIndex++;
        }

        float currentMinutes = gameTimer / 60f;
        float currentStatMultiplier = 1f + (currentMinutes * statIncreasePerMinute);
        float currentSpawnRateMultiplier = Mathf.Clamp(1f - (currentMinutes * spawnRateIncreasePerMinute), 0.1f, 1f);

        WaveConfig currentWave = waves[currentWaveIndex];
        float actualSpawnInterval = currentWave.spawnInterval * currentSpawnRateMultiplier;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= actualSpawnInterval)
        {
            spawnTimer = 0f;
            SpawnRandomEnemyFromCurrentWave(currentWave, currentStatMultiplier);
        }
    }

    private void SpawnRandomEnemyFromCurrentWave(WaveConfig wave, float statMultiplier)
    {
        if (wave.allowedEnemies.Length == 0) return;

        GameObject selectedPrefab = wave.allowedEnemies[Random.Range(0, wave.allowedEnemies.Length)];
        var correctPool = enemyPools[selectedPrefab];

        GameObject enemy = correctPool.Get();
        enemy.transform.position = GetRandomSpawnPositionOutsideScreen();

        if (enemy.TryGetComponent<EnemyBase>(out EnemyBase baseEnemyScript))
        {
            baseEnemyScript.Initialize(statMultiplier, correctPool);
        }
    }

    private ObjectPool<GameObject> CreatePoolForPrefab(GameObject prefab)
    {
        return new ObjectPool<GameObject>(
            createFunc: () => Instantiate(prefab),
            actionOnGet: (obj) => obj.SetActive(true),
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj),
            collectionCheck: true,
            defaultCapacity: 100,
            maxSize: 3000
        );
    }

    private Vector3 GetRandomSpawnPositionOutsideScreen()
    {
        float cameraHeight = mainCamera.orthographicSize;
        float cameraWidth = cameraHeight * mainCamera.aspect;
        float safeDistance = Mathf.Max(cameraWidth, cameraHeight) + spawnMargin;

        // Âncora: Pega um jogador vivo aleatoriamente para focar o spawn ao redor dele
        Transform randomActivePlayer = GameManager.Instance.activePlayers[Random.Range(0, GameManager.Instance.activePlayers.Count)];
        Vector3 centerPos = randomActivePlayer != null ? randomActivePlayer.position : mainCamera.transform.position;

        if (currentPlayerVelocity.magnitude > 0.1f && Random.value < directionalBias)
        {
            Vector3 spawnDir = currentPlayerVelocity;
            float randomAngle = Random.Range(-30f, 30f);
            Vector3 rotatedDir = Quaternion.Euler(0, 0, randomAngle) * spawnDir;
            return centerPos + (rotatedDir * safeDistance);
        }

        int side = Random.Range(0, 4);
        Vector3 randomPos = side switch
        {
            0 => new Vector3(Random.Range(-cameraWidth, cameraWidth), cameraHeight + spawnMargin, 0),
            1 => new Vector3(Random.Range(-cameraWidth, cameraWidth), -(cameraHeight + spawnMargin), 0),
            2 => new Vector3(cameraWidth + spawnMargin, Random.Range(-cameraHeight, cameraHeight), 0),
            _ => new Vector3(-(cameraWidth + spawnMargin), Random.Range(-cameraHeight, cameraHeight), 0),
        };

        return centerPos + randomPos;
    }
}