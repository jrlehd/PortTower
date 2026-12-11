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
    public Sprite qAuraSprite;
    public Sprite spaceWaveSprite;
    public Sprite eFrostSprite;
    Animator anim;
    SpriteRenderer sr;
    float qTimer;
    float wTimer;
    float eTimer;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        BalanceJsonManager.ApplyToSkills(this);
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

        float finalCooldown = GetFinalCooldown();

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

    //데모 영상용 자동 스킬 시전 (0: Q, 1: Space, 2: E)
    public void CastSkillAtWorldPos(int skillIndex, Vector3 targetWorldPos)
    {
        if (skillIndex == 0)
        {
            UseOverclock();
            return;
        }

        Vector2 dir = ((Vector2)targetWorldPos - (Vector2)transform.position);
        Vector2 aimDir = dir != Vector2.zero ? dir.normalized : Vector2.right;
        FaceDirection(aimDir.x);
        if (anim != null) anim.SetTrigger("Skill");

        if (skillIndex == 1)
        {
            wTimer = 0f;
            GameObject waveObj = new GameObject("Skill_Space_Wave_Effect");
            waveObj.transform.position = transform.position;
            PlayerSkillEffect effect = waveObj.AddComponent<PlayerSkillEffect>();
            effect.InitKnockbackWave(spaceWaveSprite, aimDir, skillRange, knockbackDistance);
        }
        else if (skillIndex == 2)
        {
            eTimer = 0f;
            GameObject frostObj = new GameObject("Skill_E_Frost_Effect");
            frostObj.transform.position = transform.position;
            PlayerSkillEffect effect = frostObj.AddComponent<PlayerSkillEffect>();
            effect.InitFrostDart(eFrostSprite, targetWorldPos, 1.8f, stunDuration);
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
            if (anim != null)
            {
                anim.SetTrigger("Skill");
            }
            nearestTower.ActivateOverclock(overclockDuration);
            SpawnOverclockAura(nearestTower.transform.position);
            Debug.Log($"타워 오버클럭 발동! {overclockDuration}초간 공속/사거리 2배");
        }
        else
        {
            Debug.Log("주변에 오버클럭할 타워가 없습니다.");
        }
    }

    //진형 압축 넉백 (Space)
    void UseKnockback()
    {
        wTimer = 0f;
        Vector2 aimDir = GetMouseAimDirection();
        FaceDirection(aimDir.x);

        if (anim != null)
        {
            anim.SetTrigger("Skill");
        }

        GameObject waveObj = new GameObject("Skill_Space_Wave_Effect");
        waveObj.transform.position = transform.position;
        PlayerSkillEffect effect = waveObj.AddComponent<PlayerSkillEffect>();
        effect.InitKnockbackWave(spaceWaveSprite, aimDir, skillRange, knockbackDistance);

        Debug.Log("진형 압축 넉백 발동!");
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
        FaceDirection(targetPos.x - transform.position.x);

        if (anim != null)
        {
            anim.SetTrigger("Skill");
        }

        GameObject frostObj = new GameObject("Skill_E_Frost_Effect");
        frostObj.transform.position = transform.position;
        PlayerSkillEffect effect = frostObj.AddComponent<PlayerSkillEffect>();
        effect.InitFrostDart(eFrostSprite, targetPos, 1.8f, stunDuration);
    }

    //마우스 커서 방향 반환
    Vector2 GetMouseAimDirection()
    {
        if (Mouse.current != null && Camera.main != null)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 dir = (Vector2)mouseWorldPos - (Vector2)transform.position;
            if (dir != Vector2.zero)
            {
                return dir.normalized;
            }
        }
        if (sr != null && sr.flipX == true)
        {
            return Vector2.left;
        }
        return Vector2.right;
    }

    //입력 방향에 맞춰 캐릭터 좌우 반전
    void FaceDirection(float dirX)
    {
        if (sr == null)
        {
            return;
        }
        if (dirX < -0.01f)
        {
            sr.flipX = true;
        }
        else if (dirX > 0.01f)
        {
            sr.flipX = false;
        }
    }

    //Q 오버클럭 오라 이펙트 생성
    void SpawnOverclockAura(Vector3 towerPos)
    {
        if (qAuraSprite == null)
        {
            return;
        }

        GameObject auraObj = new GameObject("Skill_Q_Aura_Effect");
        auraObj.transform.position = towerPos;
        PlayerSkillEffect effect = auraObj.AddComponent<PlayerSkillEffect>();
        effect.InitOverclockAura(qAuraSprite, overclockDuration);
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
