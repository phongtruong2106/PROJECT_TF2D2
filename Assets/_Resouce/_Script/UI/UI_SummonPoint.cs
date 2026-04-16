using TMPro;
using UnityEngine;

public class UI_SummonPoint : NewMonoBehaviour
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
        this.UpadtePointSummer();
    }

    private void UpadtePointSummer()
    {
        int point = SummonManager.Instance.GetPoint();
        text.text = "Point: " + point;
    }
}