using UnityEngine;

//관통형 타워
public class PiercingTower : TowerBase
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
