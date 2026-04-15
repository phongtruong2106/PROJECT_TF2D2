using UnityEngine;

[System.Serializable]
public class Wave
{
    public EnemyData enemyType;
    public int totalEnemy = 20;

    [Header("Spawn Settings")]
    public int minPerBatch = 3;
    public int maxPerBatch = 5;

    public float minDelayBetweenBatch = 5f;
    public float maxDelayBetweenBatch = 6f;
}