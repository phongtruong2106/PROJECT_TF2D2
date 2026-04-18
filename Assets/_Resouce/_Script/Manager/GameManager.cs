
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : NewMonoBehaviour
{
    public static GameManager Instance;

    public GameState CurrentState { get; private set; }
    [SerializeField] private Button startBattleButton;
    [SerializeField] private UI_Controller uiController;
    public UI_Controller _uiController => uiController;
    [SerializeField] private float spawnDelay = 5f;
    [Header("Win Condition")]
    [SerializeField] private int totalEnemyToWin = 20;
    private int currentKilled = 0;
    [SerializeField] private SummonManager summonManager;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        CurrentState = GameState.Preparing;
        totalEnemyToWin = summonManager.maxPoint;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUIController();
        this.LoadSM();
    }
    private void LoadSM()
    {
        if (summonManager != null) return;
        summonManager = FindObjectOfType<SummonManager>();
    }
    private void LoadUIController()
    {
        if (uiController != null) return;
        uiController = FindObjectOfType<UI_Controller>();
    }
    public void StartBattle()
    {
        CurrentState = GameState.Playing;
        uiController._uiDeckChoice.HideToLeft();
        Debug.Log("BATTLE START");
        SummonManager.Instance.StartRegen();
        StartCoroutine(StartSpawnDelay());
    }
    public void LoseGame()
    {
        CurrentState = GameState.Lose;
        _uiController._uiLose.ShowLose();
        EnemySpawner.Instance.StopSpawning();
        SummonManager.Instance.StopRegen();
        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }
    private IEnumerator StartSpawnDelay()
    {
        yield return new WaitForSeconds(spawnDelay);

        EnemySpawner.Instance.StartSpawning();
    }
    public void RefreshStartButton(int currentSelected)
    {
        startBattleButton.interactable = currentSelected > 0;
    }
    private void OnEnemyRemoved()
    {
        if (CurrentState != GameState.Playing) return;

        currentKilled++;

        if (currentKilled >= totalEnemyToWin)
        {
            WinGame();
        }
    }
    public void WinGame()
    {
        CurrentState = GameState.Win;

        EnemySpawner.Instance.StopSpawning();
        SummonManager.Instance.StopRegen();

        Time.timeScale = 0f;

        Debug.Log("YOU WIN");

        _uiController._uiLose.ShowWin();
    }
    protected override void OnEnable()
    {
        Enemy.OnAnyEnemyRemoved += OnEnemyRemoved;
    }

    private void OnDisable()
    {
        Enemy.OnAnyEnemyRemoved -= OnEnemyRemoved;
    }
}