using UnityEngine;
using UnityEngine.UI;

public class StartBattleButton : NewMonoBehaviour
{
    [SerializeField] private Button button;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadButton();
    }

    protected override void Awake()
    {
        base.Awake();
        button.interactable = false;
        TowerDeckChoiceManagers.OnSelectionChanged += UpdateState;
    }

    private void LoadButton()
    {
        if (button != null) return;
        button = GetComponent<Button>();
    }
    private void OnDestroy()
    {
        TowerDeckChoiceManagers.OnSelectionChanged -= UpdateState;
    }

    private void UpdateState(int count)
    {
        button.interactable = count > 0;
    }

    public void OnClickStart()
    {
        GameManager.Instance.StartBattle();

    }

}