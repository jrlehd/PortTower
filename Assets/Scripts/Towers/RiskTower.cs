using System.Collections.Generic;
using UnityEngine;

//리스크형 타워
public class RiskTower : TowerBase
{
    public float speedBoostMultiplier = 1.8f;
    public float boostDuration = 1.0f;

    void Start()
    {
        attackRange = 8f;
        attackInterval = 1.5f;
        attackDamage = 15;
    }

    //광역 폭딜 및 적 이동속도 증가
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
                Debug.DrawLine(transform.position, enemy.transform.position, Color.magenta, 0.2f);
                enemy.TakeDamage(dmg);
                enemy.ApplySpeedModifier(speedBoostMultiplier, boostDuration);
            }
        }
    }
}
