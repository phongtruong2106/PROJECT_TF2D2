using TMPro;
using UnityEngine;

public class Tower_Deck_Count_Slot : NewMonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countText;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCountText();
    }
    private void LoadCountText()
    {
        if (countText != null) return;
        countText = gameObject.GetComponentInChildren<TextMeshProUGUI>();
    }
    public void SetCount(int current, int max)
    {
        countText.text = current + "/" + max + " Tower";
    }
}