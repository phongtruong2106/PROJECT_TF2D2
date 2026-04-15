using UnityEngine;

[CreateAssetMenu(menuName = "PROJECT2D_TOWERDEFENT/EnemyData")]
public class EnemyData : ScriptableObject
{
    public GameObject prefab;
    public float speed;
    public int hp;
}