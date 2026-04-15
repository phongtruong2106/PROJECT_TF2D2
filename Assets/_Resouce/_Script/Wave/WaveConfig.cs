using UnityEngine;

[System.Serializable]
public class WaveConfig
{
    public string waveName;

    [Header("Spawn Setup")]
    public Path[] spawnPaths; 

    [Header("Enemy Setup")]
    public EnemyData[] enemyTypes;

    [Header("Amount")]
    public int totalEnemy;

    [Header("Timing")]
    public float delayBetweenSpawn = 0.5f;
}