using UnityEngine;

//룩 타워 (직선 관통 포격)
public class RookTower : TowerBase
{
    public GameObject projectilePrefab;

    void Start()
    {
        attackInterval = 2f;
        attackDamage = 10;
    }

    //관통 투사체 발사
    public override void Attack()
    {
        if (currentTarget == null || projectilePrefab == null)
        {
            return;
        }

        Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
        GameObject projObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        PiercingProjectile proj = projObj.GetComponent<PiercingProjectile>();
        if (proj != null)
        {
            proj.InitProjectile(direction, GetFinalDamage());
        }
    }
}
