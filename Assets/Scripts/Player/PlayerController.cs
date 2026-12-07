using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//플레이어 컨트롤러
public class PlayerController : MonoBehaviour
{
    public static Transform playerTransform;
    public InputActionAsset iaa;
    public SpriteRenderer mapRenderer;
    public TowerBuilder towerBuilder;
    public float playerMargin = 0.5f;
    public float moveSpeed = 3.2f;
    public float attackRange = 1.4f;
    public float attackAngle = 110f;
    public int attackDamage = 5;
    public float attackCooldown = 0.9f;
    public float attackHitDelay = 0.2f;
    public float minX = -15f;
    public float maxX = 15f;
    public float minY = -10f;
    public float maxY = 10f;
    InputActionMap playerMap;
    InputAction moveAction;
    InputAction attackAction;
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    Vector2 moveInput;
    Vector2 targetPos;
    Vector2 attackAimDir = Vector2.right;
    bool isMovingToTarget;
    bool isWaitingHit;
    float attackTimer;
    float hitDelayTimer;

    void Awake()
    {
        playerTransform = transform;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        if (iaa != null)
        {
            playerMap = iaa.FindActionMap("Player");
            if (playerMap != null)
            {
                playerMap.Enable();
                moveAction = playerMap.FindAction("Move");
                attackAction = playerMap.FindAction("Attack");
            }
        }
        if (towerBuilder == null)
        {
            towerBuilder = FindFirstObjectByType<TowerBuilder>();
        }
        UpdateMapBounds();
    }

    //맵 크기에 맞춰 플레이어 이동 경계 자동 설정
    public void UpdateMapBounds()
    {
        if (mapRenderer == null)
        {
            SpriteRenderer[] renderers = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].gameObject.name.Contains("Map_Base") == true)
                {
                    mapRenderer = renderers[i];
                    break;
                }
            }
        }

        if (mapRenderer != null)
        {
            Bounds b = mapRenderer.bounds;
            minX = b.min.x + playerMargin;
            maxX = b.max.x - playerMargin;
            minY = b.min.y + playerMargin;
            maxY = b.max.y - playerMargin;
        }
    }

    void Update()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            if (anim != null)
            {
                anim.SetBool("isMoving", false);
            }
            return;
        }
        GetInput();
        UpdateAnimation();
        UpdateAttackHitDelay();
        CheckAttack();
    }

    //이동 애니메이션 및 좌우 반전 갱신
    void UpdateAnimation()
    {
        bool moving = moveInput.magnitude > 0.01f;
        if (anim != null)
        {
            anim.SetBool("isMoving", moving);
        }

        if (sr != null && isWaitingHit == false)
        {
            if (moveInput.x < -0.01f)
            {
                sr.flipX = true;
            }
            else if (moveInput.x > 0.01f)
            {
                sr.flipX = false;
            }
        }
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
        ApplyMovement();
        ClampPositionAndVelocity();
    }

    //입력 감지
    void GetInput()
    {
        //키보드 입력 우선 감지
        if (moveAction != null && moveAction.IsPressed() == true)
        {
            moveInput = moveAction.ReadValue<Vector2>();
            isMovingToTarget = false;
            return;
        }

        //마우스 우클릭 감지
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame == true)
        {
            if (Camera.main != null)
            {
                Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                targetPos = new Vector2(mouseWorldPos.x, mouseWorldPos.y);
                isMovingToTarget = true;
            }
        }

        //마우스 목표 지점으로 이동 처리
        if (isMovingToTarget == true)
        {
            float distance = Vector2.Distance(transform.position, targetPos);
            if (distance <= 0.1f)
            {
                isMovingToTarget = false;
                moveInput = Vector2.zero;
            }
            else
            {
                moveInput = (targetPos - (Vector2)transform.position).normalized;
            }
        }
        else
        {
            moveInput = Vector2.zero;
        }
    }

    //플레이어 이동
    void ApplyMovement()
    {
        if (rb != null)
        {
            float finalSpeed = moveSpeed;
            if (MainManager.instance != null)
            {
                finalSpeed += MainManager.instance.playerSpeedBonus;
            }
            rb.linearVelocity = moveInput * finalSpeed;
        }
    }

    //경계 제어
    void ClampPositionAndVelocity()
    {
        if (rb == null)
        {
            return;
        }

        Vector2 pos = transform.position;
        Vector2 vel = rb.linearVelocity;

        if (pos.x < minX)
        {
            pos.x = minX;
            if (vel.x < 0f) vel.x = 0f;
        }
        else if (pos.x > maxX)
        {
            pos.x = maxX;
            if (vel.x > 0f) vel.x = 0f;
        }

        if (pos.y < minY)
        {
            pos.y = minY;
            if (vel.y < 0f) vel.y = 0f;
        }
        else if (pos.y > maxY)
        {
            pos.y = maxY;
            if (vel.y > 0f) vel.y = 0f;
        }

        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
        rb.linearVelocity = vel;
    }

    //공격 입력 확인
    void CheckAttack()
    {
        float finalCooldown = attackCooldown;
        if (MainManager.instance != null)
        {
            finalCooldown = Mathf.Max(0.2f, attackCooldown - MainManager.instance.playerCooldownBonus);
        }

        attackTimer += Time.deltaTime;
        if (attackTimer >= finalCooldown && attackAction != null && attackAction.WasPressedThisFrame() == true)
        {
            if (towerBuilder != null && (towerBuilder.isMenuOpen == true || towerBuilder.IsPointerOnBuildableTile() == true))
            {
                return;
            }
            attackTimer = 0f;
            PerformAttack();
        }
    }

    //기본 공격 시작 (마우스 방향 바라보고 애니메이션 재생)
    void PerformAttack()
    {
        attackAimDir = GetAimDirectionToMouse();
        if (sr != null)
        {
            if (attackAimDir.x < -0.01f)
            {
                sr.flipX = true;
            }
            else if (attackAimDir.x > 0.01f)
            {
                sr.flipX = false;
            }
        }

        if (anim != null)
        {
            anim.SetTrigger("Attack");
        }

        isWaitingHit = true;
        hitDelayTimer = attackHitDelay;
    }

    //마우스 커서 방향 반환 (마우스 없으면 현재 바라보는 방향)
    Vector2 GetAimDirectionToMouse()
    {
        if (Mouse.current != null && Camera.main != null)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 dir = (Vector2)mouseWorldPos - (Vector2)transform.position;
            if (dir.sqrMagnitude > 0.0001f)
            {
                return dir.normalized;
            }
        }
        return GetFacingDirection();
    }

    //공격 선딜레이 후 실제 타격 판정
    void UpdateAttackHitDelay()
    {
        if (isWaitingHit == false)
        {
            return;
        }

        hitDelayTimer -= Time.deltaTime;
        if (hitDelayTimer <= 0f)
        {
            isWaitingHit = false;
            DealAttackDamage();
        }
    }

    //플레이어가 바라보는 방향 반환
    Vector2 GetFacingDirection()
    {
        if (sr != null && sr.flipX == true)
        {
            return Vector2.left;
        }
        return Vector2.right;
    }

    //주변 적에게 실제 대미지 적용 (앞쪽 부채꼴 범위)
    void DealAttackDamage()
    {
        int finalDamage = attackDamage;
        if (MainManager.instance != null)
        {
            finalDamage += MainManager.instance.playerDamageBonus;
        }

        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(transform.position, attackRange, new ContactFilter2D().NoFilter(), hits);

        Vector2 facingDir = attackAimDir.sqrMagnitude > 0.0001f ? attackAimDir : GetFacingDirection();
        float halfAngle = attackAngle * 0.5f;

        for (int i = 0; i < hits.Count; i++)
        {
            EnemyController enemy = hits[i].GetComponent<EnemyController>();
            if (enemy != null)
            {
                Vector2 dirToEnemy = ((Vector2)enemy.transform.position - (Vector2)transform.position).normalized;
                float angle = Vector2.Angle(facingDir, dirToEnemy);
                if (angle <= halfAngle)
                {
                    enemy.TakeDamage(finalDamage);
                }
            }
        }
    }

    //공격 부채꼴 범위 시각화
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector2 facingDir = attackAimDir.sqrMagnitude > 0.0001f ? attackAimDir : GetFacingDirection();
        float halfAngle = attackAngle * 0.5f;
        Vector3 leftRay = Quaternion.Euler(0f, 0f, halfAngle) * facingDir * attackRange;
        Vector3 rightRay = Quaternion.Euler(0f, 0f, -halfAngle) * facingDir * attackRange;

        Gizmos.DrawLine(transform.position, transform.position + leftRay);
        Gizmos.DrawLine(transform.position, transform.position + rightRay);
    }
}
