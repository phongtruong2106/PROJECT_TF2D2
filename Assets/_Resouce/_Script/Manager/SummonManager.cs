using UnityEngine;

public class SummonManager : NewMonoBehaviour
{
    public static SummonManager Instance;
    [Header("Point Config")]
    [SerializeField] private int maxPoint = 10;
    [SerializeField] private int currentPoint = 0;
    [SerializeField] private float regenRate = 1f;
    [Header("Tower Limit")]
    [SerializeField] private int maxTower = 5;
    private int currentTower = 0;
    private float timer;
    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }
    private void Update()
    {
        RegenPoint();
    }

    private void RegenPoint()
    {
        if (currentPoint >= maxPoint) return;

        timer += Time.deltaTime;

        if (timer >= regenRate)
        {
            timer = 0f;
            currentPoint++;
        }
    }
    public bool CanBuild(int cost)
    {
        return currentPoint >= cost && currentTower < maxTower;
    }
    public void Spend(int cost)
    {
        currentPoint -= cost;
        if (currentPoint < 0) currentPoint = 0;

        currentTower++;
    }
    public void RemoveTower()
    {
        currentTower--;
        if (currentTower < 0) currentTower = 0;
    }
    public bool CanSpend(int cost)
    {
        return currentPoint >= cost;
    }
    public int GetPoint() => currentPoint;
    public int GetCurrentTower() => currentTower;
    public int GetMaxTower() => maxTower;

}