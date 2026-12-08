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

        transform.right = target.position - transform.position;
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
