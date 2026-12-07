using System.Collections.Generic;
using UnityEngine;

//비숍 타워 (연쇄 마법 공격)
public class BishopTower : TowerBase
{
    public int maxBounces = 3;
    public float bounceRange = 3.2f;
    public Sprite lightningSprite;
    Animator anim;

    void Start()
    {
        attackRange = 4.2f;
        attackInterval = 2.0f;
        attackDamage = 20;
        anim = GetComponent<Animator>();
    }

    //연쇄 번개 발사
    public override void Attack()
    {
        if (currentTarget == null)
        {
            return;
        }

        if (anim != null)
        {
            anim.SetTrigger("Attack");
        }

        if (lightningSprite != null)
        {
            GameObject boltObj = new GameObject("Bishop_Lightning_Bolt");
            boltObj.transform.position = transform.position;
            ChainLightningProjectile bolt = boltObj.AddComponent<ChainLightningProjectile>();
            bolt.Init(currentTarget, GetFinalDamage(), maxBounces, bounceRange, lightningSprite);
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
