using UnityEngine;

//기관총형 타워
public class MachineGunTower : TowerBase
{
    void Start()
    {
        attackInterval = 0.15f;
        attackDamage = 1;
    }

    //고속 단일 연사
    public override void Attack()
    {
        if (currentTarget != null)
        {
            Debug.DrawLine(transform.position, currentTarget.transform.position, Color.yellow, 0.08f);
            currentTarget.TakeDamage(GetFinalDamage());
        }
    }
}
