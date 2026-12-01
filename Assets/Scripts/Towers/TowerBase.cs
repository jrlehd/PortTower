using System.Collections.Generic;
using UnityEngine;

//타워 공통 베이스
public class TowerBase : MonoBehaviour
{
    public int towerId;
    public float attackRange = 5f;
    public float attackInterval = 1f;
    public int attackDamage = 5;
    public bool isOverclocked = false;
    public EnemyController currentTarget;
    float attackTimer;
    float overclockTimer;

    void Update()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }
        UpdateTimer();
        FindNearestTarget();
        CheckAttack();
    }

    //오버클럭 활성화
    public void ActivateOverclock(float duration)
    {
        isOverclocked = true;
        overclockTimer = duration;
    }

    //공격 및 오버클럭 타이머 갱신
    void UpdateTimer()
    {
        if (isOverclocked == true)
        {
            overclockTimer -= Time.deltaTime;
            if (overclockTimer <= 0f)
            {
                isOverclocked = false;
            }
        }

        float speedMultiplier = 1f;
        if (isOverclocked == true)
        {
            speedMultiplier = 2f;
        }
        if (MainManager.instance != null)
        {
            speedMultiplier += MainManager.instance.towerSpeedBonus;
        }
        attackTimer += Time.deltaTime * speedMultiplier;
    }

    //최종 사거리 계산
    public float GetFinalRange()
    {
        float baseRange = attackRange;
        if (MainManager.instance != null)
        {
            baseRange += MainManager.instance.towerRangeBonus;
        }
        if (isOverclocked == true)
        {
            return baseRange * 2f;
        }
        return baseRange;
    }

    //최종 공격력 계산
    public int GetFinalDamage()
    {
        if (attackDamage <= 0)
        {
            return 0;
        }

        int finalDamage = attackDamage;
        if (MainManager.instance != null)
        {
            finalDamage += MainManager.instance.towerDamageBonus;
            finalDamage += MainManager.instance.GetTowerLevelDamageBonus(towerId);
        }
        return finalDamage;
    }

    //가장 가까운 적 탐색
    public virtual void FindNearestTarget()
    {
        float currentRange = GetFinalRange();
        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(transform.position, currentRange, new ContactFilter2D().NoFilter(), hits);

        EnemyController nearestEnemy = null;
        float minDistance = float.MaxValue;

        for (int i = 0; i < hits.Count; i++)
        {
            EnemyController enemy = hits[i].GetComponent<EnemyController>();
            if (enemy != null)
            {
                float dist = Vector2.Distance(transform.position, enemy.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    nearestEnemy = enemy;
                }
            }
        }

        currentTarget = nearestEnemy;
    }

    //공격 조건 확인
    void CheckAttack()
    {
        if (currentTarget != null && attackTimer >= attackInterval)
        {
            attackTimer = 0f;
            Attack();
        }
    }

    //공격 실행
    public virtual void Attack()
    {
        if (currentTarget != null)
        {
            Debug.DrawLine(transform.position, currentTarget.transform.position, Color.red, 0.2f);
            currentTarget.TakeDamage(GetFinalDamage());
        }
    }

    //사거리 시각화
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
