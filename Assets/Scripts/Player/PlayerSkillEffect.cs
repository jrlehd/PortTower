using System.Collections.Generic;
using UnityEngine;

//킹 스킬 이펙트 및 적 충돌 처리
public class PlayerSkillEffect : MonoBehaviour
{
    public enum EffectType
    {
        OverclockAura,
        KnockbackWave,
        FrostDart
    }

    EffectType effectType;
    SpriteRenderer sr;
    CircleCollider2D col;
    float duration;
    float elapsed;
    float maxRadius;
    float knockbackDistance;
    float stunDuration;
    Vector2 moveDir;
    Vector2 targetPos;
    float projectileSpeed = 12f;
    bool hasExploded;
    List<EnemyController> hitEnemies = new List<EnemyController>();

    //Q 오버클럭 오라 초기화
    public void InitOverclockAura(Sprite sprite, float auraDuration)
    {
        effectType = EffectType.OverclockAura;
        duration = auraDuration;
        SetupVisual(sprite, 12, new Color(1f, 0.9f, 0.35f, 0.85f));
        transform.localScale = new Vector3(0.45f, 0.45f, 1f);
    }

    //Space 넉백 파동 초기화
    public void InitKnockbackWave(Sprite sprite, Vector2 direction, float radius, float pushDistance)
    {
        effectType = EffectType.KnockbackWave;
        moveDir = direction != Vector2.zero ? direction.normalized : Vector2.right;
        maxRadius = radius;
        knockbackDistance = pushDistance;
        duration = 0.3f;
        SetupVisual(sprite, 15, new Color(0.55f, 0.9f, 1f, 0.95f));
        SetupTriggerCollider(0.55f);
        transform.localScale = new Vector3(0.25f, 0.25f, 1f);
        transform.right = moveDir;
    }

    //E 스턴 다트 초기화
    public void InitFrostDart(Sprite sprite, Vector2 destination, float frostRadius, float freezeDuration)
    {
        effectType = EffectType.FrostDart;
        targetPos = destination;
        maxRadius = frostRadius;
        stunDuration = freezeDuration;
        duration = 0.35f;
        SetupVisual(sprite, 15, new Color(0.65f, 0.95f, 1f, 0.95f));
        SetupTriggerCollider(0.35f);
        transform.localScale = new Vector3(0.22f, 0.22f, 1f);
    }

    void SetupVisual(Sprite sprite, int sortingOrder, Color tint)
    {
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;
        sr.color = tint;
    }

    void SetupTriggerCollider(float radius)
    {
        Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        col = gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = radius;
    }

    void Update()
    {
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            return;
        }

        if (effectType == EffectType.OverclockAura)
        {
            UpdateOverclockAura();
        }
        else if (effectType == EffectType.KnockbackWave)
        {
            UpdateKnockbackWave();
        }
        else if (effectType == EffectType.FrostDart)
        {
            UpdateFrostDart();
        }
    }

    void UpdateOverclockAura()
    {
        elapsed += Time.deltaTime;
        transform.Rotate(0f, 0f, 45f * Time.deltaTime);
        float pulse = 0.45f + Mathf.Sin(elapsed * 4f) * 0.04f;
        transform.localScale = new Vector3(pulse, pulse, 1f);

        if (elapsed >= duration)
        {
            Destroy(gameObject);
        }
    }

    void UpdateKnockbackWave()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        float waveSpeed = maxRadius / duration;
        transform.position += (Vector3)(moveDir * waveSpeed * Time.deltaTime);

        float currentScale = Mathf.Lerp(0.25f, 0.45f, t);
        transform.localScale = new Vector3(currentScale, currentScale, 1f);

        if (sr != null)
        {
            Color c = sr.color;
            c.a = Mathf.Lerp(0.95f, 0f, t);
            sr.color = c;
        }

        if (elapsed >= duration)
        {
            Destroy(gameObject);
        }
    }

    void UpdateFrostDart()
    {
        if (hasExploded == false)
        {
            Vector2 currentPos = transform.position;
            Vector2 nextPos = Vector2.MoveTowards(currentPos, targetPos, projectileSpeed * Time.deltaTime);
            transform.position = new Vector3(nextPos.x, nextPos.y, 0f);
            transform.Rotate(0f, 0f, 360f * Time.deltaTime);

            if (Vector2.Distance(nextPos, targetPos) <= 0.05f)
            {
                TriggerFrostBurst();
            }
            return;
        }

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        float burstScale = Mathf.Lerp(0.25f, 0.55f, t);
        transform.localScale = new Vector3(burstScale, burstScale, 1f);

        if (sr != null)
        {
            Color c = sr.color;
            c.a = Mathf.Lerp(1f, 0f, t);
            sr.color = c;
        }

        if (elapsed >= duration)
        {
            Destroy(gameObject);
        }
    }

    //스턴 다트 적중 또는 목표 지점 폭발 처리 (수업 코드 방식)
    void TriggerFrostBurst()
    {
        if (hasExploded == true)
        {
            return;
        }
        hasExploded = true;
        elapsed = 0f;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        int stunnedCount = 0;
        for (int i = 0; i < enemies.Length; i++)
        {
            float dist = Vector2.Distance(transform.position, enemies[i].transform.position);
            if (dist <= maxRadius)
            {
                EnemyController enemy = enemies[i].GetComponent<EnemyController>();
                if (enemy != null && hitEnemies.Contains(enemy) == false)
                {
                    hitEnemies.Add(enemy);
                    enemy.ApplySpeedModifier(0f, stunDuration);
                    stunnedCount++;
                }
            }
        }

        Debug.Log($"스턴 다트 명중! 적 {stunnedCount}마리 {stunDuration}초 정지");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyController enemy = collision.GetComponent<EnemyController>();
        if (enemy == null)
        {
            return;
        }

        if (effectType == EffectType.KnockbackWave)
        {
            if (hitEnemies.Contains(enemy) == false)
            {
                hitEnemies.Add(enemy);
                Vector2 backDir = enemy.GetKnockbackDirection();
                enemy.transform.position += (Vector3)(backDir * knockbackDistance);
                enemy.PlayKnockbackAnim();
            }
        }
        else if (effectType == EffectType.FrostDart)
        {
            if (hasExploded == false)
            {
                TriggerFrostBurst();
            }
            else if (hitEnemies.Contains(enemy) == false)
            {
                hitEnemies.Add(enemy);
                enemy.ApplySpeedModifier(0f, stunDuration);
            }
        }
    }
}
