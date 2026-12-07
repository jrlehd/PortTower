using System.Collections.Generic;
using UnityEngine;

//비숍 타워 연쇄 번개 투사체
public class ChainLightningProjectile : MonoBehaviour
{
    public float moveSpeed = 18f;
    EnemyController currentTarget;
    int currentDamage;
    int maxHits;
    int hitCount;
    float chainRange;
    List<EnemyController> hitEnemies = new List<EnemyController>();

    //연쇄 번개 초기화
    public void Init(EnemyController firstTarget, int startDamage, int maxBounceCount, float bounceRadius, Sprite sprite)
    {
        currentTarget = firstTarget;
        currentDamage = startDamage;
        maxHits = maxBounceCount;
        chainRange = bounceRadius;

        SpriteRenderer sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 6;
        transform.localScale = new Vector3(0.14f, 0.14f, 1f);
    }

    void Update()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }

        if (currentTarget == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPos = currentTarget.transform.position;
        Vector2 dir = ((Vector2)targetPos - (Vector2)transform.position);
        if (dir.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        if (Vector2.Distance(transform.position, targetPos) <= 0.2f)
        {
            HitCurrentTarget();
        }
    }

    //현재 대상 타격 후 다음 적 탐색
    void HitCurrentTarget()
    {
        if (currentTarget != null)
        {
            hitEnemies.Add(currentTarget);
            currentTarget.TakeDamage(currentDamage);
        }

        hitCount++;
        if (hitCount >= maxHits)
        {
            Destroy(gameObject);
            return;
        }

        currentDamage = Mathf.Max(1, currentDamage / 2);
        currentTarget = FindNextTarget(transform.position);
        if (currentTarget == null)
        {
            Destroy(gameObject);
        }
    }

    //아직 맞지 않은 가장 가까운 다음 적 탐색
    EnemyController FindNextTarget(Vector3 originPos)
    {
        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(originPos, chainRange, new ContactFilter2D().NoFilter(), hits);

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
