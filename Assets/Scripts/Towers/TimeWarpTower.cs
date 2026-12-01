using System.Collections.Generic;
using UnityEngine;

//시간 왜곡 타워
public class TimeWarpTower : TowerBase
{
    public float slowMultiplier = 0.1f;
    public float slowDuration = 0.3f;

    void Start()
    {
        attackDamage = 0;
        attackInterval = 0.2f;
    }

    //범위 내 모든 적 감속
    public override void Attack()
    {
        float currentRange = GetFinalRange();
        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(transform.position, currentRange, new ContactFilter2D().NoFilter(), hits);

        for (int i = 0; i < hits.Count; i++)
        {
            EnemyController enemy = hits[i].GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.ApplySpeedModifier(slowMultiplier, slowDuration);
            }
        }
    }
}
