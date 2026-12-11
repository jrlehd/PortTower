using UnityEngine;

//나이트 타워 (고속 연사)
public class KnightTower : TowerBase
{
    public GameObject bulletPrefab;
    public Animator effectAnim;
    Animator anim;

    void Start()
    {
        attackInterval = 0.15f;
        attackDamage = 1;
        BalanceJsonManager.ApplyToTower(this);
        anim = GetComponent<Animator>();
    }

    //고속 단일 연사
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

        if (bulletPrefab != null)
        {
            GameObject bulletObj = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Bullet bullet = bulletObj.GetComponent<Bullet>();
            if (bullet != null)
            {
                bullet.SetUp(currentTarget.transform, GetFinalDamage());
            }
        }
        else
        {
            Debug.DrawLine(transform.position, currentTarget.transform.position, Color.yellow, 0.08f);
            currentTarget.TakeDamage(GetFinalDamage());
        }
    }
}
