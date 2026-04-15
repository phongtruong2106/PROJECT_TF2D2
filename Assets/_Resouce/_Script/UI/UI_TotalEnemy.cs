
using TMPro;
using UnityEngine;

public class UI_TotalEnemy : NewMonoBehaviour
{
    [SerializeField] private TextMeshProUGUI totalEnemyText;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTotalEnemyText();
    }
    private void LoadTotalEnemyText()
    {
        if (totalEnemyText != null) return;
        totalEnemyText = gameObject.GetComponentInChildren<TextMeshProUGUI>();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        EnemySpawner.OnEnemyCountChanged += UpdateUI;
    }
    private void OnDisable()
    {
        EnemySpawner.OnEnemyCountChanged -= UpdateUI;
    }
    private void UpdateUI(int count)
    {
        totalEnemyText.text = $"Enemy: {count}";
    }
}