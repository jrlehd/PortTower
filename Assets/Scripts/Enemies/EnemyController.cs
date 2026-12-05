using UnityEngine;

//적 컨트롤러
public class EnemyController : MonoBehaviour
{
    public WaypointPath path;
    public GameObject goldPrefab;
    public float moveSpeed = 3f;
    public float verticalSpeedRatio = 0.75f;
    public int maxHealth = 10;
    public int currentHealth;
    public int rewardGold = 10;
    public float dieDelay = 0.6f;
    public float pathSpread = 0.35f;
    int currentWaypointIndex;
    float speedMultiplier = 1f;
    float speedTimer;
    float hitFlashTimer;
    bool isDead;
    Vector2 pathOffset;
    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;
    GameObject hpBarRoot;
    Transform hpBarFill;
    Color originalColor = Color.white;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        if (sr != null)
        {
            originalColor = sr.color;
        }
    }

    void Start()
    {
        currentHealth = maxHealth;
        pathOffset = new Vector2(Random.Range(-pathSpread, pathSpread), Random.Range(-pathSpread, pathSpread));
        InitPathPosition();
        CreateHealthBar();
    }

    //적 머리 위 체력바 생성
    void CreateHealthBar()
    {
        Texture2D tex = new Texture2D(2, 2);
        tex.SetPixel(0, 0, Color.white);
        tex.SetPixel(1, 0, Color.white);
        tex.SetPixel(0, 1, Color.white);
        tex.SetPixel(1, 1, Color.white);
        tex.Apply();
        Sprite barSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);

        hpBarRoot = new GameObject("EnemyHpBar");
        hpBarRoot.transform.SetParent(transform);
        hpBarRoot.transform.localPosition = new Vector3(0f, 0.65f, 0f);

        GameObject bgObj = new GameObject("Bg");
        bgObj.transform.SetParent(hpBarRoot.transform);
        bgObj.transform.localPosition = Vector3.zero;
        bgObj.transform.localScale = new Vector3(0.95f, 0.14f, 1f);
        SpriteRenderer bgSr = bgObj.AddComponent<SpriteRenderer>();
        bgSr.sprite = barSprite;
        bgSr.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);
        bgSr.sortingOrder = 19;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(hpBarRoot.transform);
        fillObj.transform.localPosition = Vector3.zero;
        fillObj.transform.localScale = new Vector3(0.9f, 0.09f, 1f);
        SpriteRenderer fillSr = fillObj.AddComponent<SpriteRenderer>();
        fillSr.sprite = barSprite;
        fillSr.color = new Color(0.25f, 0.9f, 0.35f, 1f);
        fillSr.sortingOrder = 20;
        hpBarFill = fillObj.transform;
    }

    //체력바 갱신
    void UpdateHealthBar()
    {
        if (hpBarFill == null || maxHealth <= 0)
        {
            return;
        }

        float ratio = Mathf.Clamp01((float)currentHealth / maxHealth);
        float maxW = 0.9f;
        hpBarFill.localScale = new Vector3(maxW * ratio, 0.09f, 1f);
        hpBarFill.localPosition = new Vector3(-(maxW - maxW * ratio) * 0.5f, 0f, 0f);
    }

    void Update()
    {
        if (isDead == true)
        {
            return;
        }
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }
        UpdateSpeedModifier();
        UpdateHitFlash();
    }

    void FixedUpdate()
    {
        if (isDead == true || (MainManager.instance != null && MainManager.instance.IsGameStopped() == true))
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
                if (hpBarRoot != null)
        {
            Destroy(hpBarRoot);
        }

        if (anim != null)
                {
                    anim.SetBool("isFrozen", false);
                }
            }
        }
    }

    //이동속도 배율 적용
    public void ApplySpeedModifier(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        speedTimer = duration;
        if (anim != null && multiplier <= 0f)
        {
            anim.SetBool("isFrozen", true);
        }
    }

    //넉백 피격 애니메이션 재생
    public void PlayKnockbackAnim()
    {
        if (anim != null && isDead == false)
        {
            anim.SetTrigger("Knockback");
        }
    }

    //몬스터가 왔던 경로의 역방향 반환
    public Vector2 GetKnockbackDirection()
    {
        if (path == null || path.waypoints.Count == 0)
        {
            return Vector2.left;
        }

        int prevIdx = currentWaypointIndex - 1;
        if (prevIdx < 0)
        {
            prevIdx = 0;
        }
        if (prevIdx >= path.waypoints.Count)
        {
            prevIdx = path.waypoints.Count - 1;
        }

        Vector2 dir = (Vector2)path.waypoints[prevIdx].position - (Vector2)transform.position;
        if (dir.magnitude < 0.1f && prevIdx > 0)
        {
            dir = (Vector2)path.waypoints[prevIdx - 1].position - (Vector2)transform.position;
        }

        if (dir.magnitude < 0.01f)
        {
            return Vector2.left;
        }

        return dir.normalized;
    }

    //경로 시작 위치 설정
    void InitPathPosition()
    {
        if (path != null && path.waypoints.Count > 0)
        {
            transform.position = (Vector2)path.waypoints[0].position + pathOffset;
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
        Vector2 targetPos = (Vector2)targetPoint.position + pathOffset;
        Vector2 direction = (targetPos - currentPos).normalized;

        if (rb != null)
        {
            float baseSpeed = moveSpeed * speedMultiplier;
            float vx = direction.x * baseSpeed;
            float vy = direction.y * baseSpeed * verticalSpeedRatio;
            rb.linearVelocity = new Vector2(vx, vy);
        }

        if (sr != null)
        {
            if (direction.x < -0.01f)
            {
                sr.flipX = true;
            }
            else if (direction.x > 0.01f)
            {
                sr.flipX = false;
            }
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
        UpdateHealthBar();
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

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        if (hpBarRoot != null)
        {
            Destroy(hpBarRoot);
        }

        if (anim != null)
        {
            anim.SetTrigger("Die");
            Destroy(gameObject, dieDelay);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
