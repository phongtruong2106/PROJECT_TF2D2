using UnityEngine;

public class UI_Controller : NewMonoBehaviour
{
    [SerializeField] private UI_TotalEnemy uiTotalEnemy;
    public UI_TotalEnemy _uiTotalEnemy => uiTotalEnemy;
    
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUITotalEnemy();
    }
    private void LoadUITotalEnemy()
    {
        if (uiTotalEnemy != null) return;
        uiTotalEnemy = gameObject.GetComponentInChildren<UI_TotalEnemy>();
    }
}