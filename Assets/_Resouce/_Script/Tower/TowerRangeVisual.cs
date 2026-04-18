using UnityEngine;

public class TowerRangeVisual : NewMonoBehaviour
{
    [SerializeField] private Transform circle;
    [SerializeField] private float scaleMultiplier = 2f; 
    

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCircle();
    }
    private void LoadCircle()
    {
        if (circle != null) return;
        circle =  gameObject.GetComponentInChildren<Transform>();
    }
    public void SetRange(float range)
    {
        float diameter = range * scaleMultiplier;
        circle.localScale = new Vector3(diameter, diameter, 1f);
    }

    public void Show()
    {
        circle.gameObject.SetActive(true);
    }

    public void Hide()
    {
        circle.gameObject.SetActive(false);
    }
}