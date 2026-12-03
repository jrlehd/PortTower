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
    public float moveSpeed = 5f;
    public float attackRange = 2f;
    public int attackDamage = 5;
    public float attackCooldown = 0.7f;
    public float minX = -15f;
    public float maxX = 15f;
    public float minY = -10f;
    public float maxY = 10f;
    InputActionMap playerMap;
    InputAction moveAction;
    InputAction attackAction;
    Rigidbody2D rb;
    Vector2 moveInput;
    Vector2 targetPos;
    bool isMovingToTarget;
    float attackTimer;

    void Awake()
    {
        playerTransform = transform;
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (iaa != null)
        {
            playerMap = iaa.FindActionMap("Player");
            moveAction = playerMap.FindAction("Move");
            attackAction = playerMap.FindAction("Attack");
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
            return;
        }
        GetInput();
        CheckAttack();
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

    //기본 공격
    void PerformAttack()
    {
        int finalDamage = attackDamage;
        if (MainManager.instance != null)
        {
            finalDamage += MainManager.instance.playerDamageBonus;
        }

        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(transform.position, attackRange, new ContactFilter2D().NoFilter(), hits);

        for (int i = 0; i < hits.Count; i++)
        {
            EnemyController enemy = hits[i].GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage(finalDamage);
            }
        }
    }

    //공격 범위 시각화
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
