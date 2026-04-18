using UnityEngine;

public class Slot : NewMonoBehaviour
{
    [SerializeField] private SpriteRenderer slotImage;
    [SerializeField] private float smoothSpeed = 8f;
    private Color normalColor = new Color(0, 1, 1, 0.4f);  
    private Color hideColor = new Color(0, 1, 1, 0);
    private Color hoverColor = new Color(1, 0, 0, 0.4f);
    private Color targetColor;

    
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlotImage();
    }
    private void LoadSlotImage()
    {
        if (slotImage != null) return;
        slotImage = gameObject.GetComponentInChildren<SpriteRenderer>();
    }
     protected override void Start()
    {
        base.Start();
        SlotManager.Instance.Register(this);
        targetColor = hideColor;
        slotImage.color = hideColor;
    }

    private void Update()
    {
        slotImage.color = Color.Lerp(
            slotImage.color,
            targetColor,
            Time.deltaTime * smoothSpeed
        );
    }

    public void Hide()
    {
        targetColor = hideColor;
    }

    public void Show()
    {
        targetColor = normalColor;
    }

    public void Hover()
    {
        targetColor = hoverColor;
    }

    public void UnHover()
    {
        targetColor = normalColor;
    }
}