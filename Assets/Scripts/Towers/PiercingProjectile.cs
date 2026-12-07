using System.Collections.Generic;
using UnityEngine;

//관통 투사체
public class PiercingProjectile : MonoBehaviour
{
    public float speed = 12f;
    public float lifeTime = 2f;
    public int damage = 10;
    Vector2 moveDirection;
    List<EnemyController> hitEnemies = new List<EnemyController>();

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }
        MoveProjectile();
    }

    //방향 및 데미지 설정
    public void InitProjectile(Vector2 direction, int dmg)
    {
        moveDirection = direction.normalized;
        damage = dmg;
        if (moveDirection.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    //투사체 직진 이동
    void MoveProjectile()
    {
        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
    }

    //적 관통 피격
    void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyController enemy = collision.GetComponent<EnemyController>();
        if (enemy != null && hitEnemies.Contains(enemy) == false)
        {
            hitEnemies.Add(enemy);
            enemy.TakeDamage(damage);
        }
    }
}
