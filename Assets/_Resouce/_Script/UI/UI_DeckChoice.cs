using UnityEngine;

public class UI_DeckChoice : NewMonoBehaviour
{
    [SerializeField] private RectTransform content;
    public RectTransform _content => content;
    [Header("Position")]
    [SerializeField] private Vector2 showPos;
    [SerializeField] private Vector2 hidePos;

    [Header("Animation")]
    [SerializeField] private float speed = 8f;
    private Vector2 targetPos;
    protected override void Awake()
    {
        base.Awake();
        targetPos = showPos;
        content.anchoredPosition = showPos;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadContent();
    }
    private void LoadContent()
    {
        if (content != null) return;
        content = GetComponent<RectTransform>();
    }
    private void Update()
    {

    }
    public void Show()
    {
        if (content != null)
        {
            content.gameObject.SetActive(true);
        }
    }
    public void HideToLeft()
    {
        content.anchoredPosition = hidePos;
    }

}