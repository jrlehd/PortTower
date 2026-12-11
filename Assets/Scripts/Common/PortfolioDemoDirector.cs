using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

//10~15초 포트폴리오 쇼케이스 영상 자동 연출 디렉터 (데모 전용 씬에 배치)
public class PortfolioDemoDirector : MonoBehaviour
{
    public float demoEnemySpawnInterval = 0.45f;
    public int demoPawnCount = 8;
    TowerBuilder towerBuilder;
    WaveManager waveManager;
    PlayerController player;
    PlayerSkills playerSkills;
    List<Vector3Int> demoCells = new List<Vector3Int>();
    bool isRunning;

    void Start()
    {
        StartCoroutine(RunDemoShowcase());
    }

    IEnumerator RunDemoShowcase()
    {
        yield return new WaitForSeconds(0.15f);

        towerBuilder = FindAnyObjectByType<TowerBuilder>();
        waveManager = FindAnyObjectByType<WaveManager>();
        player = FindAnyObjectByType<PlayerController>();
        playerSkills = FindAnyObjectByType<PlayerSkills>();

        //시작 패널 자동 닫기 및 데모용 자원/나이트 해금 세팅
        PanelRenderer panelRenderer = FindAnyObjectByType<PanelRenderer>();
        if (panelRenderer != null)
        {
            panelRenderer.RegisterUIReloadCallback((r, root, v) =>
            {
                VisualElement startPanel = root.Q<VisualElement>("StartPanel");
                if (startPanel != null) startPanel.AddToClassList("hidden");
            });
        }

        if (MainManager.instance != null)
        {
            MainManager.instance.StartGame();
            MainManager.instance.currentGold = 999;
            MainManager.instance.currentWave = 1;
            if (MainManager.instance.unlockedTowers.Count > 2)
            {
                MainManager.instance.unlockedTowers[2] = true;
            }
        }

        FindDemoBuildCells();
        isRunning = true;

        //1) 룩 -> 비숍 -> 나이트 타워 순차 설치 (0.3s ~ 1.8s)
        for (int i = 0; i < 3 && i < demoCells.Count; i++)
        {
            if (towerBuilder != null)
            {
                towerBuilder.InstallTowerAtCell(demoCells[i], i);
            }
            yield return new WaitForSeconds(0.55f);
        }

        //2) 폰 8마리 + 보스 1마리 빠르게 스폰 (2.0s ~ 5.5s)
        StartCoroutine(SpawnDemoWave());

        //3) 킹이 전선 근처로 이동 후 평타 + Q(타워 오버클럭) 시전
        yield return new WaitForSeconds(1.8f);
        Vector3 fightPos = GetCenterEnemyPosOrDefault();
        if (player != null)
        {
            yield return MovePlayerTo(fightPos + new Vector3(-1.8f, 0f, 0f), 0.9f);
            player.AttackAtWorldPos(fightPos);
        }

        yield return new WaitForSeconds(0.6f);
        if (playerSkills != null)
        {
            playerSkills.CastSkillAtWorldPos(0, transform.position); // Q 오버클럭
        }

        //4) E(스턴 다트) + Space(넉백 파동) 연속 시전
        yield return new WaitForSeconds(1.4f);
        Vector3 enemyPos = GetCenterEnemyPosOrDefault();
        if (playerSkills != null)
        {
            playerSkills.CastSkillAtWorldPos(2, enemyPos); // E 서리 스턴
        }

        yield return new WaitForSeconds(1.0f);
        enemyPos = GetCenterEnemyPosOrDefault();
        if (playerSkills != null)
        {
            playerSkills.CastSkillAtWorldPos(1, enemyPos); // Space 넉백
        }

        //5) 오버클럭 타워 3종 + 보스 교전 하이라이트 감상 (3.5s)
        yield return new WaitForSeconds(3.5f);

        //6) 포탈 오픈 -> 킹 포탈 진입 -> 증강 3종 선택 UI 표시로 마무리
        if (waveManager != null && waveManager.portalObject != null)
        {
            Vector3 portalPos = player != null ? player.transform.position + new Vector3(2.5f, 0f, 0f) : Vector3.zero;
            waveManager.portalObject.transform.position = portalPos;
            waveManager.portalObject.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            if (player != null)
            {
                yield return MovePlayerTo(portalPos, 1.2f);
            }
        }

        isRunning = false;
    }

    IEnumerator SpawnDemoWave()
    {
        if (waveManager == null || waveManager.path == null || waveManager.path.waypoints.Count == 0)
        {
            yield break;
        }

        for (int i = 0; i < demoPawnCount; i++)
        {
            SpawnSingleEnemy(waveManager.enemyPrefab);
            yield return new WaitForSeconds(demoEnemySpawnInterval);
        }

        if (waveManager.bossPrefab != null)
        {
            SpawnSingleEnemy(waveManager.bossPrefab);
        }
    }

    void SpawnSingleEnemy(GameObject prefab)
    {
        if (prefab == null || waveManager == null || waveManager.path == null) return;

        GameObject obj = Instantiate(prefab, waveManager.path.waypoints[0].position, Quaternion.identity);
        EnemyController enemy = obj.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.path = waveManager.path;
        }
        if (MainManager.instance != null)
        {
            MainManager.instance.remainingEnemies++;
        }
    }

    void FindDemoBuildCells()
    {
        demoCells.Clear();
        if (towerBuilder == null || towerBuilder.buildable == null) return;

        Tilemap tm = towerBuilder.buildable;
        Vector3 refPos = waveManager != null && waveManager.path != null && waveManager.path.waypoints.Count > 1
            ? waveManager.path.waypoints[1].position
            : Vector3.zero;

        List<Vector3Int> allCells = new List<Vector3Int>();
        foreach (Vector3Int cell in tm.cellBounds.allPositionsWithin)
        {
            if (tm.HasTile(cell) == true)
            {
                allCells.Add(cell);
            }
        }

        allCells.Sort((a, b) =>
        {
            float da = Vector2.Distance(refPos, tm.GetCellCenterWorld(a));
            float db = Vector2.Distance(refPos, tm.GetCellCenterWorld(b));
            return da.CompareTo(db);
        });

        for (int i = 0; i < 3 && i < allCells.Count; i++)
        {
            demoCells.Add(allCells[i]);
        }
    }

    Vector3 GetCenterEnemyPosOrDefault()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length > 0)
        {
            return enemies[0].transform.position;
        }
        return waveManager != null && waveManager.path != null && waveManager.path.waypoints.Count > 1
            ? waveManager.path.waypoints[1].position
            : Vector3.zero;
    }

    IEnumerator MovePlayerTo(Vector3 destination, float duration)
    {
        if (player == null) yield break;

        Animator anim = player.GetComponentInChildren<Animator>();
        SpriteRenderer sr = player.GetComponentInChildren<SpriteRenderer>();
        Vector3 startPos = player.transform.position;
        float t = 0f;

        if (sr != null) sr.flipX = destination.x < startPos.x;
        if (anim != null) anim.SetBool("isMoving", true);

        while (t < duration && isRunning == true)
        {
            t += Time.deltaTime;
            player.transform.position = Vector3.Lerp(startPos, destination, Mathf.Clamp01(t / duration));
            yield return null;
        }

        if (anim != null) anim.SetBool("isMoving", false);
    }
}
