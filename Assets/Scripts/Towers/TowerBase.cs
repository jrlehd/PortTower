using UnityEngine;

//타워 공통 베이스
public class TowerBase : MonoBehaviour
{
    public int towerId;
    public int towerLevel = 1;
    public int maxTowerLevel = 3;
    public int upgradeGoldCost = 20;
    public float attackRange = 5f;
    public float attackInterval = 1f;
    public int attackDamage = 5;
    public float buildDuration = 1.0f;
    public float buildBarOffsetY = -0.55f;
    public bool isOverclocked = false;
    public EnemyController currentTarget;
    float attackTimer;
    float overclockTimer;
    float buildTimer;
    bool isConstructing;
    bool skipConstruction;
    SpriteRenderer towerRenderer;
    GameObject buildBarRoot;
    Transform buildBarFill;
    float buildBarMaxWidth = 1f;
    float buildBarHeight = 0.11f;
    float buildBarFillY;
    static Sprite sharedBarSprite;

    void Awake()
    {
        towerRenderer = GetComponent<SpriteRenderer>();
        if (skipConstruction == false && buildDuration > 0f)
        {
            BeginConstruction();
        }
    }

    void Update()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }
        if (isConstructing == true)
        {
            UpdateConstruction();
            return;
        }
        UpdateTimer();
        FindNearestTarget();
        CheckAttack();
        OnTowerUpdate();
    }

    //자식 타워별 추가 업데이트 훅
    protected virtual void OnTowerUpdate()
    {
    }

    //건설 게이지 생략 (이어하기 복원용)
    public void SkipConstruction()
    {
        skipConstruction = true;
        if (isConstructing == true)
        {
            FinishConstruction();
        }
    }

    //건설 시작 및 진행 게이지 생성
    void BeginConstruction()
    {
        isConstructing = true;
        buildTimer = 0f;

        if (towerRenderer != null)
        {
            Color c = towerRenderer.color;
            c.a = 0.55f;
            towerRenderer.color = c;
        }

        Transform barParent = transform.Find("Builder");
        if (barParent == null)
        {
            barParent = transform.Find("BuildBar");
        }
        Transform prefabFill = barParent != null ? barParent.Find("Fill") : null;
        if (prefabFill != null)
        {
            buildBarFill = prefabFill;
            buildBarMaxWidth = buildBarFill.localScale.x;
            buildBarHeight = buildBarFill.localScale.y;
            buildBarFillY = buildBarFill.localPosition.y;
            buildBarRoot = barParent.gameObject;
            buildBarRoot.SetActive(true);
            buildBarFill.localScale = new Vector3(0f, buildBarHeight, 1f);
            buildBarFill.localPosition = new Vector3(-buildBarMaxWidth * 0.5f, buildBarFillY, 0f);
            return;
        }

        if (sharedBarSprite == null)
        {
            Texture2D tex = new Texture2D(2, 2);
            tex.SetPixel(0, 0, Color.white);
            tex.SetPixel(1, 0, Color.white);
            tex.SetPixel(0, 1, Color.white);
            tex.SetPixel(1, 1, Color.white);
            tex.Apply();
            sharedBarSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);
        }
        Sprite barSprite = sharedBarSprite;

        buildBarRoot = new GameObject("BuildProgressBar");
        buildBarRoot.transform.SetParent(transform);
        buildBarRoot.transform.localPosition = new Vector3(0f, buildBarOffsetY, 0f);

        GameObject bgObj = new GameObject("Bg");
        bgObj.transform.SetParent(buildBarRoot.transform);
        bgObj.transform.localPosition = Vector3.zero;
        bgObj.transform.localScale = new Vector3(1.1f, 0.16f, 1f);
        SpriteRenderer bgSr = bgObj.AddComponent<SpriteRenderer>();
        bgSr.sprite = barSprite;
        bgSr.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);
        bgSr.sortingOrder = 19;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(buildBarRoot.transform);
        fillObj.transform.localPosition = new Vector3(-0.5f, 0f, 0f);
        fillObj.transform.localScale = new Vector3(0f, 0.11f, 1f);
        SpriteRenderer fillSr = fillObj.AddComponent<SpriteRenderer>();
        fillSr.sprite = barSprite;
        fillSr.color = new Color(1f, 0.82f, 0.25f, 1f);
        fillSr.sortingOrder = 20;
        buildBarFill = fillObj.transform;
    }

    //건설 게이지 갱신
    void UpdateConstruction()
    {
        buildTimer += Time.deltaTime;
        float ratio = Mathf.Clamp01(buildTimer / buildDuration);
        if (buildBarFill != null)
        {
            buildBarFill.localScale = new Vector3(buildBarMaxWidth * ratio, buildBarHeight, 1f);
            buildBarFill.localPosition = new Vector3(-(buildBarMaxWidth - buildBarMaxWidth * ratio) * 0.5f, buildBarFillY, 0f);
        }

        if (buildTimer >= buildDuration)
        {
            FinishConstruction();
        }
    }

    //건설 완료 처리
    void FinishConstruction()
    {
        isConstructing = false;
        if (towerRenderer != null)
        {
            Color c = towerRenderer.color;
            c.a = 1f;
            towerRenderer.color = c;
        }
        if (buildBarRoot != null)
        {
            buildBarRoot.SetActive(false);
        }
    }

    //건설 게이지 바를 타일 기준 월드 위치에 고정
    public void SetBuildBarWorldPos(Vector3 worldPos)
    {
        if (buildBarRoot != null)
        {
            buildBarRoot.transform.position = worldPos;
        }
    }

    //오버클럭 활성화
    public void ActivateOverclock(float duration)
    {
        isOverclocked = true;
        overclockTimer = duration;
    }

    //인게임 타워 레벨업
    public bool UpgradeInGame()
    {
        if (towerLevel >= maxTowerLevel || MainManager.instance == null)
        {
            return false;
        }

        if (MainManager.instance.UseGold(upgradeGoldCost) == true)
        {
            ApplyLevelUpStats();
            Debug.Log($"타워 강화 완료! (Lv.{towerLevel})");
            return true;
        }
        return false;
    }

    //저장된 타워 레벨 복원
    public void ApplySavedLevel(int targetLevel)
    {
        while (towerLevel < targetLevel && towerLevel < maxTowerLevel)
        {
            ApplyLevelUpStats();
        }
    }

    //레벨업 스탯 증가
    void ApplyLevelUpStats()
    {
        towerLevel++;
        upgradeGoldCost += 10;
        if (attackDamage > 0)
        {
            attackDamage += 2;
        }
        attackRange += 0.5f;
        attackInterval = Mathf.Max(0.1f, attackInterval * 0.85f);
    }

    //공격 및 오버클럭 타이머 갱신
    void UpdateTimer()
    {
        if (isOverclocked == true)
        {
            overclockTimer -= Time.deltaTime;
            if (overclockTimer <= 0f)
            {
                isOverclocked = false;
            }
        }

        float speedMultiplier = 1f;
        if (isOverclocked == true)
        {
            speedMultiplier = 2f;
        }
        attackTimer += Time.deltaTime * speedMultiplier;
    }

    //최종 사거리 계산
    public float GetFinalRange()
    {
        float baseRange = attackRange;
        if (MainManager.instance != null)
        {
            baseRange += MainManager.instance.towerRangeBonus;
        }
        if (isOverclocked == true)
        {
            return baseRange * 2f;
        }
        return baseRange;
    }

    //최종 공격력 계산
    public int GetFinalDamage()
    {
        if (attackDamage <= 0)
        {
            return 0;
        }

        int finalDamage = attackDamage;
        if (MainManager.instance != null)
        {
            finalDamage += MainManager.instance.towerDamageBonus;
        }
        return finalDamage;
    }

    //가장 가까운 적 탐색
    public virtual void FindNearestTarget()
    {
        float currentRange = GetFinalRange();
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        EnemyController nearestEnemy = null;
        float shortestDistance = currentRange;

        for (int i = 0; i < enemies.Length; i++)
        {
            float dist = Vector2.Distance(transform.position, enemies[i].transform.position);
            if (dist <= shortestDistance)
            {
                shortestDistance = dist;
                nearestEnemy = enemies[i].GetComponent<EnemyController>();
            }
        }

        currentTarget = nearestEnemy;
    }

    //공격 조건 확인
    void CheckAttack()
    {
        if (currentTarget != null && attackTimer >= attackInterval)
        {
            attackTimer = 0f;
            Attack();
        }
    }

    //공격 실행
    public virtual void Attack()
    {
        if (currentTarget == null)
        {
            return;
        }

        Debug.DrawLine(transform.position, currentTarget.transform.position, Color.red, 0.2f);
        currentTarget.TakeDamage(GetFinalDamage());
    }

    //사거리 시각화
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
