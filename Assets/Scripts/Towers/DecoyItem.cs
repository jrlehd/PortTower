using UnityEngine;

//미끼 허수아비
public class DecoyItem : MonoBehaviour
{
    public int durability = 3;
    public float stunDuration = 2f;
    public float lifeTime = 8f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    //적 접촉 시 일시 정지
    void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyController enemy = collision.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.ApplySpeedModifier(0f, stunDuration);
            durability--;

            if (durability <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
