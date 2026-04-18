using System;
using System.Collections;
using UnityEngine;

public class Enemy : NewMonoBehaviour
{
    public static event Action OnAnyEnemyRemoved;
    [SerializeField] private Enemy_HealthBar healthBar;


    private Path path;
    private int currentIndex = 0;

    private float speed;
    [SerializeField] private int hp;
    [SerializeField] private Animator animator;
    private bool isDead = false;
    public static event Action OnEnemyReachedEnd;
    public static event Action OnEnemyKilled;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.Load_EnemyHealthBar();
        this.Load_Animator();
    }
    private void Load_Animator()
    {
        if (animator != null) return;
        animator = gameObject.GetComponentInChildren<Animator>();
    }
    private void Load_EnemyHealthBar()
    {
        if (healthBar != null) return;
        healthBar = GetComponentInChildren<Enemy_HealthBar>();
    }

    public void Init(EnemyData data, Path path)
    {
        this.path = path;
        this.speed = data.speed;
        this.hp = data.hp;

        transform.position = path.GetPoint(0).position;

        healthBar.Init(hp);
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (path == null) return;

        if (currentIndex >= path.Length)
        {
            ReachEnd();
            return;
        }

        Transform target = path.GetPoint(currentIndex);

        Vector2 dir = (target.position - transform.position).normalized;

        if (dir.magnitude > 0.01f)
        {
            animator.SetFloat("MoveX", dir.x);
            animator.SetFloat("MoveY", dir.y);
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            currentIndex++;
        }
    }

    public void TakeDamage(int dmg)
    {
        hp -= dmg;

        healthBar.Change(-dmg);

        if (hp <= 0)
        {
            Die();
        }
    }
    public float GetProgress()
    {
        return currentIndex;
    }
    private void Die()
    {
        if (isDead) return;
        isDead = true;
        OnAnyEnemyRemoved?.Invoke();
        OnEnemyKilled?.Invoke();
        speed = 0;
        GetComponent<Collider2D>().enabled = false;
        animator.SetTrigger("Die");
        StartCoroutine(WaitDeath());
    }
    private IEnumerator WaitDeath()
    {
        yield return new WaitForSeconds(0.5f);

        Destroy(gameObject);
    }

    private void ReachEnd()
    {
        Debug.Log("Enemy reached end!");
        OnEnemyReachedEnd?.Invoke();
        OnAnyEnemyRemoved?.Invoke();
        Destroy(gameObject);
    }
}