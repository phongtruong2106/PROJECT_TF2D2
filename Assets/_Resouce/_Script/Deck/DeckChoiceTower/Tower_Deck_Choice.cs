using UnityEngine;
using UnityEngine.UI;

public class Tower_Deck_Choice : NewMonoBehaviour
{
    [SerializeField] private TowerDeckData towerDeckData;
    [SerializeField] private Image towerImage;
    [SerializeField] private Image towerImageIsChoice;
    [SerializeField] private TowerSlotController slotController;
    private bool isSelected = false;

    protected override void Start()
    {
        base.Start();
        towerImage.sprite = towerDeckData.icon;
        SetSelected(false);
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        towerImage.sprite = towerDeckData.icon;
    }
    public void OnPointerClick()
    {
        TowerDeckChoiceManagers.Instance.Select(this);
    }

    public void SetSelected(bool value)
    {
        isSelected = value;

        if (towerImageIsChoice != null)
            towerImageIsChoice.gameObject.SetActive(isSelected);

        if (isSelected)
        {
            slotController.AddTower(towerDeckData);
        }
        else
        {
            slotController.RemoveTower(towerDeckData);
        }
    }
}