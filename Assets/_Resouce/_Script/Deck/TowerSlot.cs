using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TowerSlot : NewMonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image towerImage;
    [SerializeField] private Image ImageDataNull;

    [SerializeField] private TowerDeckData towerData;
    [SerializeField] private TextMeshProUGUI towerCountText;

    [SerializeField] private float disabledAlpha = 0.4f;
    [SerializeField] private float normalAlpha = 1f;


    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private float normalY = -100f;
    [SerializeField] private float disabledY = -261f;
    [SerializeField] private float moveSpeed = 10f;

    private float targetY;

    private bool isAvailable = true;

    private bool isDragging = false;
    protected override void Start()
    {
        base.Start();
        TowerSlotManager.Instance.Register(this);
        targetY = normalY;
        rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x,normalY);
    }
    private void Update()
    {
        Vector2 pos = rectTransform.anchoredPosition;

        pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * moveSpeed);

        rectTransform.anchoredPosition = pos;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTowerImage();
        this.LoadTowerCountText();
        this.LoadRectTransform();
    }
    private void LoadRectTransform()
    {
        if (this.rectTransform != null) return;
        this.rectTransform = GetComponent<RectTransform>();
    }
    private void LoadTowerCountText()
    {
        if (this.towerCountText != null) return;
        this.towerCountText = GetComponentInChildren<TextMeshProUGUI>();
    }
    private void LoadTowerImage()
    {
        if (this.towerImage != null) return;
        this.towerImage = GetComponentInChildren<Image>();
    }

    public void SetTowerData(TowerDeckData data)
    {
        towerData = data;

        if (towerImage != null && data != null && towerCountText != null)
        {
            towerImage.sprite = data.icon;
            towerCountText.text = data.cost.ToString();

        }
        RefreshState();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (towerData == null) return;
        if (!isAvailable) return;
        isDragging = true;

        TowerPreviewManager.Instance.StartPreview(towerData);

        SlotManager.Instance.ShowAll();
    }
    public void RefreshState()
    {
        bool hasData = towerData != null;

        bool enoughGold = hasData && SummonManager.Instance.CanBuild(towerData.cost);

        isAvailable = hasData && enoughGold;

        if (!isAvailable)
            SetDisabled();
        else
            SetNormal();
    }
    private void SetDisabled()
    {
        towerImage.color = new Color(0.5f, 0.5f, 0.5f, disabledAlpha);

        targetY = disabledY;
    }

    private void SetNormal()
    {
        towerImage.color = new Color(1f, 1f, 1f, normalAlpha);

        targetY = normalY;
    }
    public void OnDrag(PointerEventData eventData)
    {
        
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
    }
}