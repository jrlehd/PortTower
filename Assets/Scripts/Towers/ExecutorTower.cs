using UnityEngine;

//처형자 타워
public class ExecutorTower : TowerBase
{
    public float percentDamage = 0.15f;

    void Start()
    {
        attackRange = 6f;
        attackInterval = 3.0f;
        attackDamage = 0;
    }

    //현재 체력 비례 데미지 부여
    public override void Attack()
    {
        if (currentTarget == null)
        {
            return;
        }

        int dmg = Mathf.Max(1, Mathf.RoundToInt(currentTarget.currentHealth * percentDamage));
        Debug.DrawLine(transform.position, currentTarget.transform.position, Color.black, 0.3f);
        currentTarget.TakeDamage(dmg);
    }
}
