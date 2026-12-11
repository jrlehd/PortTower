using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

//웨이브 매니저
public class WaveManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject bossPrefab;
    public WaypointPath path;
    public GameObject portalObject;
    public Transform portalSpawnPoint;
    public TowerBuilder towerBuilder;
    public List<GameObject> mapPrefabs = new List<GameObject>();
    public float spawnInterval = 1.5f;
    public float waveDelay = 3f;
    public int baseEnemiesPerWave = 5;
    public int maxWavesPerStage = 5;
    GameObject currentMapInstance;
    int spawnedCount;
    int currentWaveTargetCount;
    float spawnTimer;
    float nextSpawnDelay = 0.5f;
    float waveDelayTimer;
    bool isSpawning;
    bool isWaitingNextWave;

    void Start()
    {
        BalanceJsonManager.ApplyToWave(this);
        if (portalObject != null)
        {
            portalObject.SetActive(false);
        }

        if (MainManager.instance != null && MainManager.instance.isResumingWave == true)
        {
            MainManager.instance.isResumingWave = false;
            StartWave(MainManager.instance.currentWave);
            return;
        }

        if (MainManager.instance == null || MainManager.instance.isGameActive == true)
        {
            StartStage();
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (MainManager.instance != null && MainManager.instance.IsGameStopped() == true)
        {
            dt = 0f;
            return;
        }

        HandleSpawning(dt);
        CheckWaveClear();
        HandleNextWaveDelay(dt);
    }

    //스테이지 시작
    public void StartStage()
    {
        if (portalObject != null)
        {
            portalObject.SetActive(false);
        }

        if (MainManager.instance != null)
        {
            MainManager.instance.currentWave = 1;
            MainManager.instance.isStageCleared = false;
        }

        LoadStageMap();
        StartWave(1);
    }

    //스테이지 맵 프리팹 교체
    void LoadStageMap()
    {
        if (mapPrefabs.Count == 0)
        {
            return;
        }

        if (currentMapInstance != null)
        {
            Destroy(currentMapInstance);
        }

        if (towerBuilder != null)
        {
            towerBuilder.ClearAllTowers();
        }

        int stageNum = 1;
        if (MainManager.instance != null)
        {
            stageNum = MainManager.instance.currentStage;
        }
        int mapIndex = (stageNum - 1) % mapPrefabs.Count;

        if (mapPrefabs[mapIndex] != null)
        {
            currentMapInstance = Instantiate(mapPrefabs[mapIndex], Vector3.zero, Quaternion.identity);
            WaypointPath foundPath = currentMapInstance.GetComponentInChildren<WaypointPath>();
            if (foundPath != null)
            {
                path = foundPath;
            }

            if (towerBuilder != null)
            {
                Transform buildableChild = currentMapInstance.transform.Find("Grid/BuildableTilemap");
                if (buildableChild == null)
                {
                    buildableChild = currentMapInstance.transform.Find("BuildableTilemap");
                }
                if (buildableChild != null)
                {
                    towerBuilder.buildable = buildableChild.GetComponent<Tilemap>();
                }
            }
        }
    }

    //웨이브 시작
    public void StartWave(int waveNumber)
    {
        int stageBonus = 0;
        if (MainManager.instance != null)
        {
            stageBonus = (MainManager.instance.currentStage - 1) * 3;
            MainManager.instance.currentWave = waveNumber;
        }

        currentWaveTargetCount = baseEnemiesPerWave + (waveNumber - 1) * 3 + stageBonus;
        spawnedCount = 0;
        spawnTimer = 0f;
        isSpawning = true;
        isWaitingNextWave = false;

        int stageNumber = 1;
        if (MainManager.instance != null)
        {
            MainManager.instance.remainingEnemies = currentWaveTargetCount;
            stageNumber = MainManager.instance.currentStage;
        }

        Debug.Log($"스테이지 {stageNumber} - 웨이브 {waveNumber} 시작! (총 {currentWaveTargetCount}마리)");
    }

    //적 스폰 처리
    void HandleSpawning(float dt)
    {
        if (isSpawning == false)
        {
            return;
        }

        spawnTimer += dt;
        if (spawnTimer >= nextSpawnDelay)
        {
            spawnTimer = 0f;
            nextSpawnDelay = Random.Range(0.35f, spawnInterval);
            SpawnEnemy();
        }
    }

    //적 생성
    void SpawnEnemy()
    {
        if (enemyPrefab == null || path == null || path.waypoints.Count == 0)
        {
            return;
        }

        GameObject prefabToSpawn = enemyPrefab;
        if (bossPrefab != null && MainManager.instance != null)
        {
            if (MainManager.instance.currentStage >= MainManager.instance.maxStages && MainManager.instance.currentWave == maxWavesPerStage && spawnedCount == currentWaveTargetCount - 1)
            {
                prefabToSpawn = bossPrefab;
                Debug.Log("보스 몬스터 등장!");
            }
        }

        GameObject newEnemy = Instantiate(prefabToSpawn, path.waypoints[0].position, Quaternion.identity);
        EnemyController enemyCtrl = newEnemy.GetComponent<EnemyController>();
        if (enemyCtrl != null)
        {
            enemyCtrl.path = path;
            if (MainManager.instance != null && MainManager.instance.currentStage > 1)
            {
                enemyCtrl.maxHealth += (MainManager.instance.currentStage - 1) * 5;
                enemyCtrl.currentHealth = enemyCtrl.maxHealth;
            }
        }

        spawnedCount++;
        if (spawnedCount >= currentWaveTargetCount)
        {
            isSpawning = false;
        }
    }

    //웨이브 및 스테이지 클리어 확인
    void CheckWaveClear()
    {
        if (isSpawning == true || isWaitingNextWave == true || MainManager.instance == null)
        {
            return;
        }

        if (MainManager.instance.isStageCleared == true)
        {
            return;
        }

        if (MainManager.instance.remainingEnemies <= 0)
        {
            if (MainManager.instance.currentWave < maxWavesPerStage)
            {
                isWaitingNextWave = true;
                waveDelayTimer = 0f;
                Debug.Log($"웨이브 {MainManager.instance.currentWave} 클리어! {waveDelay}초 후 다음 웨이브가 시작됩니다.");
            }
            else
            {
                ClearStage();
            }
        }
    }

    //다음 웨이브 대기
    void HandleNextWaveDelay(float dt)
    {
        if (isWaitingNextWave == false)
        {
            return;
        }

        waveDelayTimer += dt;
        if (waveDelayTimer >= waveDelay)
        {
            isWaitingNextWave = false;
            StartWave(MainManager.instance.currentWave + 1);
        }
    }

    //웨이브 대기 중 여부 반환
    public bool IsWaitingNextWave()
    {
        return isWaitingNextWave;
    }

    //남은 대기 시간 반환
    public float GetRemainingWaveDelay()
    {
        return Mathf.Max(0f, waveDelay - waveDelayTimer);
    }

    //다음 웨이브 즉시 시작
    public void SkipWaveDelay()
    {
        if (isWaitingNextWave == false || MainManager.instance == null)
        {
            return;
        }

        isWaitingNextWave = false;
        MainManager.instance.AddGold(5);
        StartWave(MainManager.instance.currentWave + 1);
    }

    //스테이지 클리어 처리
    void ClearStage()
    {
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null)
        {
            pc.StopAutoMode();
        }

        SaveManager.SaveStage(MainManager.instance.currentStage);

        if (MainManager.instance.currentStage >= MainManager.instance.maxStages)
        {
            MainManager.instance.TriggerGameClear();
            return;
        }

        MainManager.instance.isStageCleared = true;
        Debug.Log($"스테이지 {MainManager.instance.currentStage} 클리어! 맵 안에 붉은 포탈이 열렸습니다.");

        if (portalObject != null)
        {
            if (portalSpawnPoint != null)
            {
                portalObject.transform.position = portalSpawnPoint.position;
            }
            portalObject.SetActive(true);
        }
    }
}
