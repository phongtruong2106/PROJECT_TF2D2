using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_TowerInfo : NewMonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadText();
    }
    private void LoadText()
    {
        if (text != null) return;
        text = GetComponentInChildren<TextMeshProUGUI>();
    }
    private void Update()
    {
        this.UpdateTowerInfo();
    }
    private void UpdateTowerInfo()
    {
        var sm = SummonManager.Instance;
        text.text = $"Tower: {sm.GetCurrentTower()}/{sm.GetMaxTower()}";
    }

}