using UnityEngine;

public class Tower_EventAnimation : NewMonoBehaviour
{
    [SerializeField] private GameObject BulletPrefab_Up;
    [SerializeField] private GameObject BulletPrefab_Down;
    [SerializeField] private GameObject BulletPrefab_Left;
    [SerializeField] private GameObject BulletPrefab_Right;
    [SerializeField] private Transform shootPoint;
    private Vector3 SpawnPos => shootPoint != null ? shootPoint.position : transform.position;
    [SerializeField] private Tower tower;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTower();
    }
    private void LoadTower()
    {
        if (tower != null) return;
        tower = gameObject.GetComponentInParent<Tower>();
    }
    public void ShootUp()
    {
        Vector2 dir = tower.GetShootDirection();

        var bullet = Instantiate(BulletPrefab_Up, shootPoint.position, Quaternion.identity);
        bullet.GetComponent<Tower_Bullet>().Init(dir);
        
    }

    public void ShootDown()
    {
        Vector2 dir = tower.GetShootDirection();

        var bullet = Instantiate(BulletPrefab_Down, shootPoint.position, Quaternion.identity);
        bullet.GetComponent<Tower_Bullet>().Init(dir);
    }

    public void ShootLeft()
    {
        Vector2 dir = tower.GetShootDirection();

        var bullet = Instantiate(BulletPrefab_Left, shootPoint.position, Quaternion.identity);
        bullet.GetComponent<Tower_Bullet>().Init(dir);
    }

    public void ShootRight()
    {
        Vector2 dir = tower.GetShootDirection();

        var bullet = Instantiate(BulletPrefab_Right, shootPoint.position, Quaternion.identity);
        bullet.GetComponent<Tower_Bullet>().Init(dir);
    }
    public void Shoot()
    {
        Vector2 dir = tower.GetShootDirection();

        GameObject prefab;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            prefab = dir.x > 0 ? BulletPrefab_Right : BulletPrefab_Left;
        }
        else
        {
            prefab = dir.y > 0 ? BulletPrefab_Up : BulletPrefab_Down;
        }

        var bullet = Instantiate(prefab, SpawnPos, Quaternion.identity);
        bullet.GetComponent<Tower_Bullet>().Init(dir);
    }
}