using TMPro;
using UnityEngine;

public class UI_Lose : NewMonoBehaviour
{
    [SerializeField] private RectTransform losePanel;
    [SerializeField] private TextMeshProUGUI text;
    [Header("Position")]
    [SerializeField] private Vector2 showPos = Vector2.zero;
    [SerializeField] private Vector2 hidePos = new Vector2(1000, 0);

    [Header("Animation")]
    [SerializeField] private float speed = 8f;

    private Vector2 targetPos;
    protected override void Awake()
    {
        base.Awake();
        losePanel.anchoredPosition = hidePos;
        targetPos = hidePos;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadLosePanel();
        this.LoadText();
    }
    private void LoadText()
    {
        if (text != null) return;
        text = losePanel.GetComponentInChildren<TextMeshProUGUI>();
    }
    private void LoadLosePanel()
    {
        if (losePanel != null) return;
        losePanel = gameObject.GetComponentInChildren<RectTransform>();
    }
    private void Update()
    {
        losePanel.anchoredPosition = Vector2.Lerp(
            losePanel.anchoredPosition,
            targetPos,
            Time.unscaledDeltaTime * speed
        );
    }
    public void ShowLose()
    {
        text.text = "Lose!";
        targetPos = showPos;
    }
    public void ShowWin()
    {
        text.text = "Win!";
        targetPos = showPos;
    }
}