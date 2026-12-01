using System.Collections.Generic;
using UnityEngine;

//근접 도넛형 타워
public class DonutTower : TowerBase
{
    void Start()
    {
        attackRange = 2.5f;
        attackInterval = 0.8f;
        attackDamage = 8;
    }

    //주변 원형 전방위 광역 타격
    public override void Attack()
    {
        float currentRange = GetFinalRange();
        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(transform.position, currentRange, new ContactFilter2D().NoFilter(), hits);

        int dmg = GetFinalDamage();
        for (int i = 0; i < hits.Count; i++)
        {
            EnemyController enemy = hits[i].GetComponent<EnemyController>();
            if (enemy != null)
            {
                Debug.DrawLine(transform.position, enemy.transform.position, Color.green, 0.15f);
                enemy.TakeDamage(dmg);
            }
        }
    }
}
