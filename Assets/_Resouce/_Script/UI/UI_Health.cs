using System.Collections.Generic;
using UnityEngine;

public class UI_Health : NewMonoBehaviour
{
    [SerializeField] private List<SpriteRenderer> health;
    private int currentHealth = 3;
    protected override void Start()
    {
        base.Start();

        currentHealth = health.Count;

        Enemy.OnEnemyReachedEnd += TakeDamage;
    }
    private void OnDestroy()
    {
        Enemy.OnEnemyReachedEnd -= TakeDamage;
    }

    private void TakeDamage()
    {
        if (currentHealth <= 0) return;

        currentHealth--;

        health[currentHealth].gameObject.SetActive(false);

        if (currentHealth <= 0)
        {
            LoseGame();
        }
    }
    private void LoseGame()
    {
        Debug.Log("GAME LOSE");

        GameManager.Instance.LoseGame();
    }
}