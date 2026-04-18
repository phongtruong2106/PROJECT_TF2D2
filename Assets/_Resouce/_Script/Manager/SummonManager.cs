using UnityEngine;

public class SummonManager : NewMonoBehaviour
{
    public static SummonManager Instance;
    [Header("Point Config")]
    public int maxPoint = 10;
    [SerializeField] private int currentPoint = 0;
    [SerializeField] private float regenRate = 1f;
    [Header("Tower Limit")]
    [SerializeField] private int maxTower = 5;
    private int currentTower = 0;
    private float timer;
    private bool isRegenStopped = false;
    private bool canRegen = false;
    [SerializeField] private bool isRegen = false;
    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }
    private void Update()
    {
        if (!isRegen) return;
        RegenPoint();
    }

    private void RegenPoint()
    {
        if (!canRegen) return;
        if (isRegenStopped) return;

        if (currentPoint >= maxPoint)
        {
            isRegenStopped = true;
            return;
        }

        timer += Time.deltaTime;

        if (timer >= regenRate)
        {
            timer = 0f;
            currentPoint++;

            TowerSlotManager.Instance.RefreshAll();
        }
    }
    public void ResetRegen()
    {
        isRegenStopped = false;
        currentPoint = 0;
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
        TowerSlotManager.Instance.RefreshAll();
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
    public void StartRegen()
    {
        canRegen = true;
        isRegen = true;
    }
    public void StopRegen()
    {
        isRegen = false;
    }
    public int GetPoint() => currentPoint;
    public int GetCurrentTower() => currentTower;
    public int GetMaxTower() => maxTower;

}