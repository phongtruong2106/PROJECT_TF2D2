using System.Collections;
using UnityEngine;

public class EnemySpawner : NewMonoBehaviour
{
    [SerializeField] private WaveConfig[] waves;

    private int currentWave = 0;

    private int totalEnemyCount; // total enemy in all waves
    public static System.Action<int> OnEnemyCountChanged;
    public static EnemySpawner Instance;
    private Coroutine spawnRoutine;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }
    protected override void Start()
    {
        CountTotalEnemy();
        OnEnemyCountChanged?.Invoke(totalEnemyCount); //
    }

    private void OnDestroy()
    {
        Enemy.OnAnyEnemyRemoved -= OnEnemyRemoved;
    }

    private void CountTotalEnemy()
    {
        totalEnemyCount = 0;

        foreach (var wave in waves)
        {
            totalEnemyCount += wave.totalEnemy;
        }
    }

    private void OnEnemyRemoved()
    {
        totalEnemyCount--;

        Debug.Log($"Enemy left: {totalEnemyCount}");
        OnEnemyCountChanged?.Invoke(totalEnemyCount);

        if (totalEnemyCount <= 0)
        {
            Debug.Log("ALL ENEMY CLEARED!");
        }
    }

    private IEnumerator RunWaves()
    {
        while (currentWave < waves.Length)
        {
            WaveConfig wave = waves[currentWave];

            Debug.Log($"Start {wave.waveName}");

            yield return StartCoroutine(SpawnWave(wave));

            Debug.Log($"End {wave.waveName}");

            currentWave++;

            yield return new WaitForSeconds(2f);
        }

        Debug.Log("DONE ALL WAVES");
    }

    private IEnumerator SpawnWave(WaveConfig wave)
    {
        for (int i = 0; i < wave.totalEnemy; i++)
        {
            Spawn(wave);

            yield return new WaitForSeconds(wave.delayBetweenSpawn);
        }
    }

    private void Spawn(WaveConfig wave)
    {
        Path path = wave.spawnPaths[Random.Range(0, wave.spawnPaths.Length)];

        EnemyData data = wave.enemyTypes[Random.Range(0, wave.enemyTypes.Length)];

        GameObject obj = Instantiate(data.prefab);

        Enemy enemy = obj.GetComponent<Enemy>();
        enemy.Init(data, path);
    }
    public void StartSpawning()
    {
        CountTotalEnemy();
        OnEnemyCountChanged?.Invoke(totalEnemyCount);

        if (spawnRoutine != null)
            StopCoroutine(spawnRoutine);

        spawnRoutine = StartCoroutine(RunWaves());

        Enemy.OnAnyEnemyRemoved -= OnEnemyRemoved;
        Enemy.OnAnyEnemyRemoved += OnEnemyRemoved;
    }


    public void StopSpawning()
    {
        if (spawnRoutine != null)
            StopCoroutine(spawnRoutine);
    }
}