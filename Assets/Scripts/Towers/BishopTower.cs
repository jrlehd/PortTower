using System.Collections.Generic;
using UnityEngine;

//비숍 타워 (연쇄 마법 공격)
public class BishopTower : TowerBase
{
    public int maxBounces = 3;
    public float bounceRange = 3.2f;
    public Sprite lightningSprite;
    public Animator effectAnim;
    public float fireDelay = 0.45f;
    Animator anim;
    bool isWaitingFire;
    float fireTimer;
    EnemyController pendingTarget;

    void Start()
    {
        attackRange = 4.2f;
        attackInterval = 2.0f;
        attackDamage = 20;
        BalanceJsonManager.ApplyToTower(this);
        anim = GetComponent<Animator>();
    }

    //공격 선딜레이 후 연쇄 번개 발사
    protected override void OnTowerUpdate()
    {
        if (isWaitingFire == false)
        {
            return;
        }

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            isWaitingFire = false;
            FireChainLightning();
        }
    }

    //연쇄 번개 발사 예약 (이펙트 먼저 재생)
    public override void Attack()
    {
        if (currentTarget == null)
        {
            return;
        }

        if (effectAnim != null)
        {
            effectAnim.SetTrigger("Attack");
        }
        else if (anim != null)
        {
            anim.SetTrigger("Attack");
        }

        pendingTarget = currentTarget;
        isWaitingFire = true;
        fireTimer = fireDelay;
    }

    //실제 연쇄 번개 발사
    void FireChainLightning()
    {
        EnemyController targetToHit = pendingTarget != null ? pendingTarget : currentTarget;
        if (targetToHit == null)
        {
            return;
        }

        if (lightningSprite != null)
        {
            GameObject boltObj = new GameObject("Bishop_Lightning_Bolt");
            boltObj.transform.position = transform.position;
            ChainLightningProjectile bolt = boltObj.AddComponent<ChainLightningProjectile>();
            bolt.Init(targetToHit, GetFinalDamage(), maxBounces, bounceRange, lightningSprite);
            return;
        }

        List<EnemyController> hitEnemies = new List<EnemyController>();
        EnemyController target = targetToHit;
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
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        EnemyController nextTarget = null;
        float shortestDistance = bounceRange;

        for (int i = 0; i < enemies.Length; i++)
        {
            EnemyController enemy = enemies[i].GetComponent<EnemyController>();
            if (enemy != null && hitEnemies.Contains(enemy) == false)
            {
                float dist = Vector2.Distance(originPos, enemy.transform.position);
                if (dist <= shortestDistance)
                {
                    shortestDistance = dist;
                    nextTarget = enemy;
                }
            }
        }

        return nextTarget;
    }
}
