using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TowerSlot : NewMonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image towerImage;

    [SerializeField]  private TowerDeckData towerData;

    private bool isDragging = false;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTowerImage();
    }

    private void LoadTowerImage()
    {
        if (this.towerImage != null) return;
        this.towerImage = GetComponentInChildren<Image>();
    }

    public void SetTowerData(TowerDeckData data)
    {
        towerData = data;

        if (towerImage != null && data != null)
        {
            towerImage.sprite = data.icon;
        }
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        if (towerData == null) return;

        isDragging = true;

        TowerPreviewManager.Instance.StartPreview(towerData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
    }
}