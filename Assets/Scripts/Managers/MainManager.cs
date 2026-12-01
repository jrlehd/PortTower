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
    public int currentStage;
    public int currentWave;
    public int currentGold;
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
    public float towerSpeedBonus;
    public int metaPoints;
    public int unlockCost = 20;
    public int upgradeCost = 15;
    public int maxTowerLevel = 3;
    public List<bool> unlockedTowers = new List<bool>();
    public List<int> towerLevels = new List<int>();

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

    //메타 성장 데이터 초기화
    void InitMeta()
    {
        if (unlockedTowers.Count > 0)
        {
            return;
        }

        for (int i = 0; i < 8; i++)
        {
            unlockedTowers.Add(i < 2);
            towerLevels.Add(0);
        }
    }

    //게임 초기화
    void InitGame()
    {
        isGameActive = false;
        isGamePaused = false;
        isStageCleared = false;
        currentStage = 1;
        currentWave = 1;
        currentGold = 0;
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
        towerSpeedBonus = 0f;
    }

    //증강 카드 효과 적용
    public void ApplyAugment(int augmentId)
    {
        if (augmentId == 0)
        {
            playerDamageBonus += 3;
            Debug.Log($"증강 적용: 주인공 공격력 +3 (누적 +{playerDamageBonus})");
        }
        else if (augmentId == 1)
        {
            playerSpeedBonus += 1.5f;
            Debug.Log($"증강 적용: 주인공 이동속도 +1.5 (누적 +{playerSpeedBonus})");
        }
        else if (augmentId == 2)
        {
            skillCooldownBonus += 0.8f;
            Debug.Log($"증강 적용: Fixer 스킬 쿨타임 -0.8초 (누적 -{skillCooldownBonus}초)");
        }
        else if (augmentId == 3)
        {
            towerDamageBonus += 2;
            Debug.Log($"증강 적용: 모든 타워 공격력 +2 (누적 +{towerDamageBonus})");
        }
        else if (augmentId == 4)
        {
            towerRangeBonus += 1.0f;
            Debug.Log($"증강 적용: 모든 타워 사거리 +1.0 (누적 +{towerRangeBonus})");
        }
        else if (augmentId == 5)
        {
            baseHealth += 3;
            Debug.Log($"증강 적용: 기지 체력 +3 회복 (현재 {baseHealth})");
        }
        else if (augmentId == 6)
        {
            towerCostDiscount += 3;
            Debug.Log($"증강 적용: [고인물] 시스템 해킹 - 타워 설치/재배치 비용 -3G");
        }
        else if (augmentId == 7)
        {
            towerDamageBonus += 5;
            baseHealth = Mathf.Max(1, baseHealth - 3);
            Debug.Log($"증강 적용: [하이리스크] 유리대포 - 타워 딜 +5, 기지 체력 -3 (현재 {baseHealth})");
        }
        else if (augmentId == 8)
        {
            playerDamageBonus += 8;
            playerCooldownBonus += 0.25f;
            towerDamageBonus -= 1;
            Debug.Log("증강 적용: [고인물] 원맨쇼 빌드 - 주인공 대폭 강화, 타워 딜 -1");
        }
        else if (augmentId == 9)
        {
            bonusGoldPerKill += 3;
            Debug.Log($"증강 적용: 황금 자석 - 처치 시 추가 골드 +{bonusGoldPerKill}G");
        }
        else if (augmentId == 10)
        {
            towerSpeedBonus += 0.2f;
            Debug.Log($"증강 적용: 영구 오버클럭 회로 - 타워 공격 속도 +20%");
        }
    }

    //게임 시작
    public void StartGame()
    {
        isGameActive = true;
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
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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
            Debug.Log("게임 오버! 기지가 파괴되었습니다.");
        }
    }

    //다음 스테이지 준비
    public void PrepareNextStage()
    {
        currentStage++;
        currentWave = 1;
        currentGold = 0;
        isStageCleared = false;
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

    //연구 포인트 획득
    public void AddMetaPoints(int amount)
    {
        metaPoints += amount;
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

    //타워 해금
    public bool UnlockTower(int index)
    {
        if (index < 0 || index >= unlockedTowers.Count)
        {
            return false;
        }

        if (unlockedTowers[index] == false && metaPoints >= unlockCost)
        {
            metaPoints -= unlockCost;
            unlockedTowers[index] = true;
            Debug.Log($"타워 [{index}] 해금 완료! 남은 포인트: {metaPoints}");
            return true;
        }
        return false;
    }

    //타워 강화 비용 계산
    public int GetTowerUpgradeCost(int index)
    {
        if (index >= 0 && index < towerLevels.Count)
        {
            return upgradeCost * (towerLevels[index] + 1);
        }
        return upgradeCost;
    }

    //타워 영구 강화 (최대 3강)
    public bool UpgradeTower(int index)
    {
        if (index < 0 || index >= towerLevels.Count)
        {
            return false;
        }

        int cost = GetTowerUpgradeCost(index);
        if (unlockedTowers[index] == true && towerLevels[index] < maxTowerLevel && metaPoints >= cost)
        {
            metaPoints -= cost;
            towerLevels[index]++;
            Debug.Log($"타워 [{index}] 강화 완료! (Lv.{towerLevels[index]}) 남은 포인트: {metaPoints}");
            return true;
        }
        return false;
    }

    //타워 강화 레벨 추가 데미지 반환
    public int GetTowerLevelDamageBonus(int towerId)
    {
        if (towerId >= 0 && towerId < towerLevels.Count)
        {
            return towerLevels[towerId] * 2;
        }
        return 0;
    }
}
