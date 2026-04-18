using UnityEngine;

public class UI_Controller : NewMonoBehaviour
{
    [SerializeField] private UI_TotalEnemy uiTotalEnemy;
    public UI_TotalEnemy _uiTotalEnemy => uiTotalEnemy;
    [SerializeField] private UI_DeckChoice uiDeckChoice;
    public UI_DeckChoice _uiDeckChoice => uiDeckChoice;
    [SerializeField] private UI_Lose uiLose;
    public UI_Lose _uiLose => uiLose;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUITotalEnemy();
        this.LoadUIDeckChoice();
        this.LoadUILose();
    }
    private void LoadUILose()
    {
        if (uiLose != null) return;
        uiLose = gameObject.GetComponentInChildren<UI_Lose>();
    }
    private void LoadUITotalEnemy()
    {
        if (uiTotalEnemy != null) return;
        uiTotalEnemy = gameObject.GetComponentInChildren<UI_TotalEnemy>();
    }
    private void LoadUIDeckChoice()
    {
        if (uiDeckChoice != null) return;
        uiDeckChoice = gameObject.GetComponentInChildren<UI_DeckChoice>();
    }
}