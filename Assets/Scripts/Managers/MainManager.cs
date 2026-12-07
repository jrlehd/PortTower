using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//메인 매니저
public class MainManager : MonoBehaviour
{
    public static MainManager instance;
    public bool isGameActive;
    public bool isGamePaused;
    public bool isStageCleared;
    public bool isWaitingAugment;
    public bool isGameClear;
    public string pendingNextSceneName;
    public int currentStage;
    public int maxStages = 2;
    public int currentWave;
    public int currentGold;
    public int startingGold = 20;
    public int remainingEnemies;
    public int baseHealth = 10;
    public int playerDamageBonus;
    public float playerSpeedBonus;
    public float skillCooldownBonus;
    public int towerDamageBonus;
    public float towerRangeBonus;
    public int towerCostDiscount;
    public float playerCooldownBonus;
    public int bonusGoldPerKill;
    public int totalGamesPlayed;
    public bool justUnlockedKnight;
    public bool hasSavedRun;
    public bool isResumingWave;
    public string savedSceneName;
    public int savedStage;
    public int savedWave;
    public int savedGold;
    public int savedBaseHealth;
    public List<Vector3Int> savedTowerCells = new List<Vector3Int>();
    public List<int> savedTowerIds = new List<int>();
    public List<int> savedTowerLevels = new List<int>();
    public List<bool> unlockedTowers = new List<bool>();

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitMeta();
            InitGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //메타 해금 데이터 초기화 (0: 룩, 1: 비숍, 2: 나이트, 3: 퀸)
    void InitMeta()
    {
        if (unlockedTowers.Count > 0)
        {
            return;
        }

        unlockedTowers.Add(true);
        unlockedTowers.Add(true);
        unlockedTowers.Add(false);
        unlockedTowers.Add(false);
    }

    //게임 초기화
    void InitGame()
    {
        isGameActive = false;
        isGamePaused = false;
        isStageCleared = false;
        isWaitingAugment = false;
        isGameClear = false;
        pendingNextSceneName = "";
        currentStage = 1;
        if (SceneManager.GetActiveScene().name == "Stage2_Desert")
        {
            currentStage = 2;
        }
        currentWave = 1;
        currentGold = startingGold;
        remainingEnemies = 0;
        baseHealth = 10;
        playerDamageBonus = 0;
        playerSpeedBonus = 0f;
        skillCooldownBonus = 0f;
        towerDamageBonus = 0;
        towerRangeBonus = 0f;
        towerCostDiscount = 0;
        playerCooldownBonus = 0f;
        bonusGoldPerKill = 0;
    }

    //체스 증강 카드 3종 적용 (0: 캐슬링, 1: 앙파상, 2: 퀸스 갬빗)
    public void ApplyAugment(int augmentId)
    {
        if (augmentId == 0)
        {
            towerDamageBonus += 3;
            towerRangeBonus += 1.0f;
            skillCooldownBonus += 1.0f;
            Debug.Log("증강 적용: [캐슬링] 타워 공격력 +3, 사거리 +1.0, 스킬 쿨타임 -1.0초");
        }
        else if (augmentId == 1)
        {
            playerSpeedBonus += 2.0f;
            playerDamageBonus += 5;
            playerCooldownBonus += 0.25f;
            Debug.Log("증강 적용: [앙파상] 킹 이동속도 +2.0, 공격력 +5, 공속 증가");
        }
        else if (augmentId == 2)
        {
            towerCostDiscount += 3;
            bonusGoldPerKill += 3;
            Debug.Log("증강 적용: [퀸스 갬빗] 타워 비용 -3G, 처치당 골드 +3G");
        }
    }

    //게임 시작
    public void StartGame()
    {
        isGameActive = true;
    }

    //타이틀에서 새 게임 시작
    public void StartNewGame()
    {
        InitGame();
        isGameActive = true;
        hasSavedRun = false;
        isResumingWave = false;
        savedSceneName = "";
        savedTowerCells.Clear();
        savedTowerIds.Clear();
        savedTowerLevels.Clear();
        if (Application.CanStreamedLevelBeLoaded("MapSelectScene") == true)
        {
            SceneManager.LoadScene("MapSelectScene");
        }
        else
        {
            SceneManager.LoadScene("Stage1_Grass");
        }
    }

    //타이틀에서 이어하기
    public void ContinueGame()
    {
        if (hasSavedRun == true && savedSceneName != null && savedSceneName != "")
        {
            currentStage = savedStage;
            currentWave = savedWave;
            currentGold = savedGold;
            baseHealth = savedBaseHealth;
            isStageCleared = false;
            isWaitingAugment = false;
            isGamePaused = false;
            isGameActive = true;
            isResumingWave = true;
            SceneManager.LoadScene(savedSceneName);
        }
    }

    //메인 화면(타이틀)으로 돌아가기
    public void ReturnToTitle(bool saveProgress)
    {
        if (saveProgress == true)
        {
            hasSavedRun = true;
            savedSceneName = SceneManager.GetActiveScene().name;
            savedStage = currentStage;
            savedWave = currentWave;
            savedGold = currentGold;
            savedBaseHealth = baseHealth;
            SaveCurrentTowers();
        }
        else
        {
            hasSavedRun = false;
            isResumingWave = false;
            savedSceneName = "";
            savedTowerCells.Clear();
            savedTowerIds.Clear();
            savedTowerLevels.Clear();
        }

        isGameActive = false;
        isGamePaused = false;
        SceneManager.LoadScene("TitleScene");
    }

    //현재 씬에 설치된 타워 목록 저장
    void SaveCurrentTowers()
    {
        savedTowerCells.Clear();
        savedTowerIds.Clear();
        savedTowerLevels.Clear();

        TowerBuilder tb = FindFirstObjectByType<TowerBuilder>();
        if (tb == null)
        {
            return;
        }

        for (int i = 0; i < tb.towerCells.Count; i++)
        {
            if (i < tb.placedTowers.Count && tb.placedTowers[i] != null)
            {
                TowerBase tower = tb.placedTowers[i].GetComponent<TowerBase>();
                if (tower != null)
                {
                    savedTowerCells.Add(tb.towerCells[i]);
                    savedTowerIds.Add(tower.towerId);
                    savedTowerLevels.Add(tower.towerLevel);
                }
            }
        }
    }

    //게임 정지 여부 확인
    public bool IsGameStopped()
    {
        if (isGameActive == false || isGamePaused == true)
        {
            return true;
        }
        return false;
    }

    //게임 재시작
    public void RestartGame()
    {
        InitGame();
        isGameActive = true;
        SceneManager.LoadScene("Stage1_Grass");
    }

    //기지 피격 처리
    public void TakeBaseDamage(int damage)
    {
        if (isGameActive == false)
        {
            return;
        }

        baseHealth -= damage;
        Debug.Log($"기지 피격! 남은 기지 체력: {baseHealth}");

        if (baseHealth <= 0)
        {
            baseHealth = 0;
            isGameActive = false;
            hasSavedRun = false;
            savedSceneName = "";
            CompleteOneRun();
            Debug.Log("게임 오버! 기지가 파괴되었습니다.");
        }
    }

    //게임 클리어 처리 (최종 스테이지 완주)
    public void TriggerGameClear()
    {
        isGameActive = false;
        isGameClear = true;
        hasSavedRun = false;
        savedSceneName = "";
        CompleteOneRun();
        Debug.Log("축하합니다! 모든 스테이지를 클리어했습니다!");
    }

    //1판 종료 처리 및 나이트 타워 해금 체크
    void CompleteOneRun()
    {
        totalGamesPlayed++;
        if (totalGamesPlayed >= 1 && unlockedTowers[2] == false)
        {
            unlockedTowers[2] = true;
            justUnlockedKnight = true;
            Debug.Log("나이트 타워 해금 완료!");
        }
    }

    //다음 스테이지 준비
    public void PrepareNextStage()
    {
        currentStage++;
        currentWave = 1;
        currentGold = startingGold;
        isStageCleared = false;
        SaveManager.SaveStage(currentStage);
        Debug.Log($"스테이지 {currentStage} 진입!");
    }

    //재화 획득
    public void AddGold(int amount)
    {
        currentGold += amount;
    }

    //재화 사용
    public bool UseGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            return true;
        }
        return false;
    }

    //타워 해금 여부 확인
    public bool IsTowerUnlocked(int index)
    {
        if (index >= 0 && index < unlockedTowers.Count)
        {
            return unlockedTowers[index];
        }
        return false;
    }
}
