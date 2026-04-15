using UnityEngine;

[CreateAssetMenu(menuName = "PROJECT2D_TOWERDEFENT/Data")]
public class TowerData : ScriptableObject
{
    public TowerType type;

    public float range;
    public float fireRate;
    public int damage;

    public float buffAmount; 
}