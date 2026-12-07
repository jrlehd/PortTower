using UnityEngine;

//위치 기반 유도 발사체
public class Bullet : MonoBehaviour
{
    public float moveSpeed = 12f;
    int damage;
    Transform target;

    //타겟 및 데미지 설정
    public void SetUp(Transform targetEnemy, int bulletDmg)
    {
        target = targetEnemy;
        damage = bulletDmg;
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

        Vector2 dir = (Vector2)target.position - (Vector2)transform.position;
        if (dir.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
        float distance = Vector2.Distance(transform.position, target.position);

        if (distance < 0.15f)
        {
            Hit();
        }
    }

    //몬스터 중앙 도착 시 피격 처리
    void Hit()
    {
        EnemyController enemy = target.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
