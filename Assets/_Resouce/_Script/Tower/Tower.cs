using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private TowerData data;
    [SerializeField] private LayerMask enemyLayer;

    private float fireCooldown;
    private Enemy currentTarget;
    [SerializeField] private Animator animator;
    private Vector2 lastDir = Vector2.down;
    [SerializeField] private bool isPreview = false;

    private void Update()
    {
        if (isPreview) return;
        FindTarget();
        animator.SetBool("HasTarget", currentTarget != null);
       // RotateToTarget();
        UpdateDirection();
        Attack();
    }
    private void UpdateDirection()
    {
        if (currentTarget != null)
        {
            Vector2 dir = (currentTarget.transform.position - transform.position).normalized;

            lastDir = dir;

            animator.SetFloat("DirX", dir.x);
            animator.SetFloat("DirY", dir.y);
        }
        else
        {
            animator.SetFloat("DirX", lastDir.x);
            animator.SetFloat("DirY", lastDir.y);
        }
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

    // private void RotateToTarget()
    // {
    //     if (currentTarget == null) return;

    //     Vector3 dir = currentTarget.transform.position - transform.position;
    //     float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

    //     Quaternion targetRot = Quaternion.Euler(0, 0, angle - 90f);

    //     transform.rotation = Quaternion.RotateTowards(
    //         transform.rotation,
    //         targetRot,
    //         360f * Time.deltaTime
    //     );
    // }

    private void Attack()
    {
        if (currentTarget == null) return;

        fireCooldown -= Time.deltaTime;

        if (fireCooldown <= 0f)
        {
            animator.SetTrigger("Attack"); 
            //currentTarget.TakeDamage(data.damage);

            fireCooldown = 1f / data.fireRate;
        }
    }
    public void SetPreview(bool value)
    {
        isPreview = value;

        if (animator != null)
        {
            animator.enabled = !value; 
        }
    }
    public Vector2 GetShootDirection()
    {
        return lastDir.normalized;
    }
    private void OnDrawGizmosSelected()
    {
        if (data == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, data.range);
    }
}