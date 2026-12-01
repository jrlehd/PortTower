using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//주인공 전장 개입 스킬
public class PlayerSkills : MonoBehaviour
{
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
        List<Collider2D> hits = new List<Collider2D>();
        Physics2D.OverlapCircle(transform.position, skillRange, new ContactFilter2D().NoFilter(), hits);

        TowerBase nearestTower = null;
        float minDistance = float.MaxValue;

        for (int i = 0; i < hits.Count; i++)
        {
            TowerBase tower = hits[i].GetComponent<TowerBase>();
            if (tower == null)
            {
                TowerSlot slot = hits[i].GetComponent<TowerSlot>();
                if (slot != null && slot.installedTower != null)
                {
                    tower = slot.installedTower.GetComponent<TowerBase>();
                }
            }

            if (tower != null)
            {
                float dist = Vector2.Distance(transform.position, tower.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    nearestTower = tower;
                }
            }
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
}
