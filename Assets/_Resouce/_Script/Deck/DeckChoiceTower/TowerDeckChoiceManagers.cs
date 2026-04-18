using System.Collections.Generic;
using UnityEngine; // 

public class TowerDeckChoiceManagers : NewMonoBehaviour
{
    public static TowerDeckChoiceManagers Instance;

    private Tower_Deck_Choice currentChoice;
    private List<Tower_Deck_Choice> selected = new List<Tower_Deck_Choice>();
    public int maxSelection = 3;
    [SerializeField] private Tower_Deck_Count_Slot countUI;
    public static System.Action<int> OnSelectionChanged;
    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        UpdateUI();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCountUI();
    }
    private void LoadCountUI()
    {
        if (countUI != null) return;
        countUI = FindObjectOfType<Tower_Deck_Count_Slot>();
    }
    public void Select(Tower_Deck_Choice choice)
    {
        if (selected.Contains(choice))
        {
            selected.Remove(choice);
            choice.SetSelected(false);
        }
        else
        {
            if (selected.Count >= maxSelection) return;

            selected.Add(choice);
            choice.SetSelected(true);
        }
        UpdateUI();
        GameManager.Instance.RefreshStartButton(selected.Count);
    }
    private void UpdateUI()
    {
        if (countUI != null)
        {
            countUI.SetCount(selected.Count, maxSelection);
        }
    }
}