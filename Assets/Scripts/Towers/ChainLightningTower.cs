using System.Collections.Generic;
using UnityEngine;

//연쇄 번개 타워
public class ChainLightningTower : TowerBase
{
    public int maxBounces = 4;
    public float bounceRange = 4f;

    void Start()
    {
        attackRange = 5.5f;
        attackInterval = 1.5f;
        attackDamage = 20;
    }

    //연쇄 번개 발사
    public override void Attack()
    {
        if (currentTarget == null)
        {
            return;
        }

        List<EnemyController> hitEnemies = new List<EnemyController>();
        EnemyController target = currentTarget;
        Vector3 prevPos = transform.position;
        int currentDamage = GetFinalDamage();

        for (int i = 0; i < maxBounces; i++)
        {
            if (target == null)
            {
                break;
            }

            Debug.DrawLine(prevPos, target.transform.position, Color.cyan, 0.25f);
            target.TakeDamage(currentDamage);
            hitEnemies.Add(target);

            prevPos = target.transform.position;
            currentDamage = Mathf.Max(1, currentDamage / 2);
            target = FindNextBounceTarget(prevPos, hitEnemies);
        }
    }

    //다음 연쇄 대상 탐색
    EnemyController FindNextBounceTarget(Vector3 originPos, List<EnemyController> hitEnemies)
    {
        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(originPos, bounceRange, new ContactFilter2D().NoFilter(), hits);

        EnemyController nextTarget = null;
        float minDistance = float.MaxValue;

        for (int i = 0; i < hits.Count; i++)
        {
            EnemyController enemy = hits[i].GetComponent<EnemyController>();
            if (enemy != null && hitEnemies.Contains(enemy) == false)
            {
                float dist = Vector2.Distance(originPos, enemy.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    nextTarget = enemy;
                }
            }
        }

        return nextTarget;
    }
}



