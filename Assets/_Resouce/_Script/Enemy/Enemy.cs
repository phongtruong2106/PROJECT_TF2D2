using System;
using UnityEngine;

public class Enemy : NewMonoBehaviour
{
    public static event Action OnAnyEnemyRemoved;

    private Path path;
    private int currentIndex = 0;

    private float speed;
    [SerializeField] private int hp;

    public void Init(EnemyData data, Path path)
    {
        this.path = path;
        this.speed = data.speed;
        this.hp = data.hp;

        transform.position = path.GetPoint(0).position;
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
        OnAnyEnemyRemoved?.Invoke();
        Destroy(gameObject);
    }

    private void ReachEnd()
    {
        Debug.Log("Enemy reached end!");

        OnAnyEnemyRemoved?.Invoke();
        Destroy(gameObject);
    }
}