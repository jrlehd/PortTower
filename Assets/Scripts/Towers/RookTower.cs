using UnityEngine;

//룩 타워 (직선 관통 포격)
public class RookTower : TowerBase
{
    public GameObject projectilePrefab;
    public Animator effectAnim;
    public float fireDelay = 0.35f;
    Animator anim;
    bool isWaitingFire;
    float fireTimer;
    Vector2 pendingDirection;

    void Start()
    {
        attackInterval = 2f;
        attackDamage = 12;
        BalanceJsonManager.ApplyToTower(this);
        anim = GetComponent<Animator>();
    }

    //공격 선딜레이 후 실제 투사체 발사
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
            FireProjectile();
        }
    }

    //공격 애니메이션 먼저 재생 후 발사 예약
    public override void Attack()
    {
        if (currentTarget == null || projectilePrefab == null)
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

        pendingDirection = (currentTarget.transform.position - transform.position).normalized;
        isWaitingFire = true;
        fireTimer = fireDelay;
    }

    //실제 관통 투사체 생성
    void FireProjectile()
    {
        if (currentTarget != null)
        {
            pendingDirection = (currentTarget.transform.position - transform.position).normalized;
        }

        GameObject projObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        PiercingProjectile proj = projObj.GetComponent<PiercingProjectile>();
        if (proj != null)
        {
            proj.InitProjectile(pendingDirection, GetFinalDamage());
        }
    }
}
