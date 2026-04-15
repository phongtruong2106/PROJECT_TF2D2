using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private TowerData data;
    [SerializeField] private LayerMask enemyLayer;

    private float fireCooldown;
    private Enemy currentTarget;

    private void Update()
    {
        FindTarget();

        RotateToTarget();

        Attack();
    }

    private  void FindTarget()
    {
        if (currentTarget != null)
        {
            float dist = Vector2.Distance(transform.position, currentTarget.transform.position);

            if (dist <= data.range)
                return;
            else
                currentTarget = null;
        }


        Collider2D[] hits = Physics2D.OverlapCircleAll(
        transform.position,
        data.range,
        enemyLayer
        );

        Enemy best = null;
        float bestProgress = -Mathf.Infinity;

        foreach (var hit in hits)
        {
            Enemy e = hit.GetComponent<Enemy>();
            if (e == null) continue;

            float progress = e.GetProgress(); 

            if (progress > bestProgress)
            {
                bestProgress = progress;
                best = e;
            }
        }

        currentTarget = best;
    }

    private void RotateToTarget()
    {
        if (currentTarget == null) return;

        Vector3 dir = currentTarget.transform.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        Quaternion targetRot = Quaternion.Euler(0, 0, angle - 90f);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRot,
            360f * Time.deltaTime
        );
    }

    private void Attack()
    {
        if (currentTarget == null) return;

        fireCooldown -= Time.deltaTime;

        if (fireCooldown <= 0f)
        {
            currentTarget.TakeDamage(data.damage);

            fireCooldown = 1f / data.fireRate;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (data == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, data.range);
    }
}