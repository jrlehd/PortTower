using UnityEngine;

//미끼 공장 타워
public class DecoyFactoryTower : TowerBase
{
    public GameObject decoyPrefab;

    void Start()
    {
        attackRange = 5f;
        attackInterval = 4f;
        attackDamage = 0;
    }

    //적 위치에 미끼 투척
    public override void Attack()
    {
        if (currentTarget == null || decoyPrefab == null)
        {
            return;
        }

        Instantiate(decoyPrefab, currentTarget.transform.position, Quaternion.identity);
    }
}
