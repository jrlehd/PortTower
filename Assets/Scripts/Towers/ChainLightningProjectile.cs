using System.Collections.Generic;
using UnityEngine;

//비숍 타워 연쇄 번개 투사체 (수업 코드 방식)
public class ChainLightningProjectile : MonoBehaviour
{
    public float moveSpeed = 18f;
    Transform target;
    int dmg;
    int remainBounce = 2;
    float chainRange = 3.2f;
    List<Transform> hitEnemies = new List<Transform>();

    //연쇄 번개 초기화
    public void Init(EnemyController firstTarget, int startDamage, int maxBounceCount, float bounceRadius, Sprite sprite)
    {
        target = firstTarget.transform;
        dmg = startDamage;
        remainBounce = maxBounceCount - 1;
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

        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.right = target.position - transform.position;
        transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);

        float distance = Vector2.Distance(transform.position, target.position);
        if (distance <= 0.2f)
        {
            Hit();
        }
    }

    //대상 타격 후 다음 적 찾기
    void Hit()
    {
        EnemyController enemy = target.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.TakeDamage(dmg);
        }
        hitEnemies.Add(target);

        if (remainBounce > 0)
        {
            Transform nextTarget = FindNextTarget();
            if (nextTarget != null)
            {
                target = nextTarget;
                remainBounce--;
                dmg = Mathf.Max(1, dmg / 2);
                return;
            }
        }

        Destroy(gameObject);
    }

    //현재 적 주변에서 아직 안 맞은 가장 가까운 적 찾기
    Transform FindNextTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null;
        float shortestRange = chainRange;

        for (int i = 0; i < enemies.Length; i++)
        {
            Transform enemyTrans = enemies[i].transform;
            if (hitEnemies.Contains(enemyTrans) == true)
            {
                continue;
            }

            float dist = Vector2.Distance(target.position, enemyTrans.position);
            if (dist <= shortestRange)
            {
                shortestRange = dist;
                nearest = enemyTrans;
            }
        }

        return nearest;
    }
}
