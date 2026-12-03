using UnityEngine;

//적 컨트롤러
public class EnemyController : MonoBehaviour
{
    public WaypointPath path;
    public GameObject goldPrefab;
    public float moveSpeed = 3f;
    public int maxHealth = 10;
    public int currentHealth;
    public int rewardGold = 10;
    int currentWaypointIndex;
    float speedMultiplier = 1f;
    float speedTimer;
    float hitFlashTimer;
    bool isDead;
    Rigidbody2D rb;
    SpriteRenderer sr;
    Color originalColor = Color.white;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            originalColor = sr.color;
        }
    }

    void Start()
    {
        currentHealth = maxHealth;
        InitPathPosition();
    }

    void Update()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }
        UpdateSpeedModifier();
        UpdateHitFlash();
    }

    void FixedUpdate()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }
        MoveAlongPath();
    }

    //이동속도 버프/디버프 타이머 갱신
    void UpdateSpeedModifier()
    {
        if (speedTimer > 0f)
        {
            speedTimer -= Time.deltaTime;
            if (speedTimer <= 0f)
            {
                speedMultiplier = 1f;
            }
        }
    }

    //이동속도 배율 적용
    public void ApplySpeedModifier(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        speedTimer = duration;
    }

    //경로 시작 위치 설정
    void InitPathPosition()
    {
        if (path != null && path.waypoints.Count > 0)
        {
            transform.position = path.waypoints[0].position;
            currentWaypointIndex = 1;
        }
    }

    //경로 이동
    void MoveAlongPath()
    {
        if (path == null || path.waypoints.Count == 0)
        {
            return;
        }

        if (currentWaypointIndex >= path.waypoints.Count)
        {
            ReachGoal();
            return;
        }

        Transform targetPoint = path.waypoints[currentWaypointIndex];
        Vector2 currentPos = transform.position;
        Vector2 targetPos = targetPoint.position;
        Vector2 direction = (targetPos - currentPos).normalized;

        if (rb != null)
        {
            rb.linearVelocity = direction * (moveSpeed * speedMultiplier);
        }

        float distance = Vector2.Distance(currentPos, targetPos);
        if (distance <= 0.1f)
        {
            currentWaypointIndex++;
        }
    }

    //피격 처리
    public void TakeDamage(int damage)
    {
        if (isDead == true)
        {
            return;
        }

        currentHealth -= damage;
        if (sr != null)
        {
            sr.color = new Color(1f, 0.35f, 0.35f, 1f);
            hitFlashTimer = 0.1f;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //피격 깜빡임 복구
    void UpdateHitFlash()
    {
        if (hitFlashTimer > 0f)
        {
            hitFlashTimer -= Time.deltaTime;
            if (hitFlashTimer <= 0f && sr != null)
            {
                sr.color = originalColor;
            }
        }
    }

    //도착 처리
    void ReachGoal()
    {
        if (isDead == true)
        {
            return;
        }
        isDead = true;

        if (MainManager.instance != null)
        {
            MainManager.instance.remainingEnemies--;
            MainManager.instance.TakeBaseDamage(1);
        }
        Destroy(gameObject);
    }

    //사망 처리
    void Die()
    {
        if (isDead == true)
        {
            return;
        }
        isDead = true;

        int finalReward = rewardGold;
        if (MainManager.instance != null)
        {
            finalReward += MainManager.instance.bonusGoldPerKill;
        }

        if (goldPrefab != null)
        {
            GameObject droppedGold = Instantiate(goldPrefab, transform.position, Quaternion.identity);
            GoldItem goldItem = droppedGold.GetComponent<GoldItem>();
            if (goldItem != null)
            {
                goldItem.goldAmount = finalReward;
            }
        }
        else if (MainManager.instance != null)
        {
            MainManager.instance.AddGold(finalReward);
        }

        if (MainManager.instance != null)
        {
            MainManager.instance.remainingEnemies--;
        }
        Destroy(gameObject);
    }
}
