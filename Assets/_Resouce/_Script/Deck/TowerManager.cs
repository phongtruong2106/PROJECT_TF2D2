using UnityEngine;

public class TowerManager : NewMonoBehaviour
{
    public static TowerManager Instance;

    [SerializeField] private TowerDeckData[] towerDatas;

    private TowerDeckData currentTower;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }
 
}