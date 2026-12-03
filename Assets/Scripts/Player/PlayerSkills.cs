using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//주인공 전장 개입 스킬
public class PlayerSkills : MonoBehaviour
{
    public TowerBuilder towerBuilder;
    public float skillRange = 3.5f;
    public float overclockDuration = 5f;
    public float knockbackDistance = 2.5f;
    public float stunDuration = 2.5f;
    public float skillCooldown = 4f;
    float qTimer;
    float wTimer;
    float eTimer;

    void Start()
    {
        qTimer = skillCooldown;
        wTimer = skillCooldown;
        eTimer = skillCooldown;
    }

    void Update()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }
        UpdateCooldowns();
        CheckSkillInput();
    }

    //스킬 쿨타임 갱신
    void UpdateCooldowns()
    {
        qTimer += Time.deltaTime;
        wTimer += Time.deltaTime;
        eTimer += Time.deltaTime;
    }

    //스킬 입력 감지
    void CheckSkillInput()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        float finalCooldown = skillCooldown;
        if (MainManager.instance != null)
        {
            finalCooldown = Mathf.Max(1.0f, skillCooldown - MainManager.instance.skillCooldownBonus);
        }

        if (Keyboard.current.qKey.wasPressedThisFrame == true && qTimer >= finalCooldown)
        {
            UseOverclock();
        }
        else if (Keyboard.current.spaceKey.wasPressedThisFrame == true && wTimer >= finalCooldown)
        {
            UseKnockback();
        }
        else if (Keyboard.current.eKey.wasPressedThisFrame == true && eTimer >= finalCooldown)
        {
            UseStunDart();
        }
    }

    //타워 오버클럭 (Q)
    void UseOverclock()
    {
        TowerBase nearestTower = null;

        if (towerBuilder != null)
        {
            nearestTower = towerBuilder.FindNearestTower(transform.position, skillRange);
        }

        if (nearestTower != null)
        {
            qTimer = 0f;
            nearestTower.ActivateOverclock(overclockDuration);
            Debug.Log($"타워 오버클럭 발동! {overclockDuration}초간 공속/사거리 2배");
        }
        else
        {
            Debug.Log("주변에 오버클럭할 타워가 없습니다.");
        }
    }

    //진형 압축 넉백 (W)
    void UseKnockback()
    {
        wTimer = 0f;
        Vector2 pushDir = Vector2.right;

        if (Mouse.current != null && Camera.main != null)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 dir = (Vector2)mouseWorldPos - (Vector2)transform.position;
            if (dir.magnitude > 0.01f)
            {
                pushDir = dir.normalized;
            }
        }

        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(transform.position, skillRange, new ContactFilter2D().NoFilter(), hits);

        int pushedCount = 0;
        for (int i = 0; i < hits.Count; i++)
        {
            EnemyController enemy = hits[i].GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.transform.position += (Vector3)(pushDir * knockbackDistance);
                pushedCount++;
            }
        }

        Debug.Log($"진형 압축 넉백 발동! 적 {pushedCount}마리를 밀쳐냈습니다.");
    }

    //스턴 다트 (E)
    void UseStunDart()
    {
        if (Mouse.current == null || Camera.main == null)
        {
            return;
        }

        eTimer = 0f;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 targetPos = new Vector2(mouseWorldPos.x, mouseWorldPos.y);

        Debug.DrawLine(transform.position, targetPos, Color.white, 0.3f);

        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(targetPos, 1.8f, new ContactFilter2D().NoFilter(), hits);

        int stunnedCount = 0;
        for (int i = 0; i < hits.Count; i++)
        {
            EnemyController enemy = hits[i].GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.ApplySpeedModifier(0f, stunDuration);
                stunnedCount++;
            }
        }

        Debug.Log($"스턴 다트 명중! 적 {stunnedCount}마리 {stunDuration}초 정지");
    }

    //최종 스킬 쿨타임 반환
    public float GetFinalCooldown()
    {
        float finalCooldown = skillCooldown;
        if (MainManager.instance != null)
        {
            finalCooldown = Mathf.Max(1.0f, skillCooldown - MainManager.instance.skillCooldownBonus);
        }
        return finalCooldown;
    }

    //스킬별 남은 쿨타임 반환 (0: Q, 1: Space, 2: E)
    public float GetRemainingCooldown(int skillIndex)
    {
        float finalCooldown = GetFinalCooldown();
        float elapsed = finalCooldown;
        if (skillIndex == 0)
        {
            elapsed = qTimer;
        }
        else if (skillIndex == 1)
        {
            elapsed = wTimer;
        }
        else if (skillIndex == 2)
        {
            elapsed = eTimer;
        }

        return Mathf.Max(0f, finalCooldown - elapsed);
    }
}
