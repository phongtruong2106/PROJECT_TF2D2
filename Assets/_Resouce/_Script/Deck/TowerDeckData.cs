using UnityEngine;

[CreateAssetMenu(menuName = "PROJECT2D_TOWERDEFENT/TowerDeckData")]
public class TowerDeckData : ScriptableObject
{
    public GameObject prefab;
    public Sprite icon;
    public int cost;
    public float range;
}