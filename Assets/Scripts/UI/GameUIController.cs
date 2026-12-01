using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

//인게임 UI 컨트롤러
public class GameUIController : MonoBehaviour
{
    public WaveManager waveManager;
    public TowerBuilder towerBuilder;
    PanelRenderer panelRenderer;
    VisualElement root;
    VisualElement startPanel;
    VisualElement gameOverPanel;
    VisualElement towerBuildPanel;
    VisualElement towerManagePanel;
    VisualElement pauseMenuPanel;
    VisualElement augmentPanel;
    VisualElement towerLabPanel;
    VisualElement waveWaitBar;
    Label stageLabel;
    Label waveLabel;
    Label enemyLabel;
    Label goldLabel;
    Label metaLabel;
    Label healthLabel;
    Label gameOverInfoLabel;
    Label buildCostLabel;
    Label labPointsLabel;
    Label waveWaitLabel;
    Button startButton;
    Button restartButton;
    Button closeBuildButton;
    Button relocateButton;
    Button demolishButton;
    Button closeManageButton;
    Button menuButton;
    Button resumeButton;
    Button pauseRestartButton;
    Button quitButton;
    Button openLabFromStartBtn;
    Button openLabFromOverBtn;
    Button closeLabButton;
    Button nextWaveNowButton;
    TowerSlot currentTargetSlot;
    bool hasShownAugment;
    List<string> towerNames = new List<string> { "관통형", "기관총형", "시간 왜곡", "미끼 공장", "근접 도넛형", "처형자", "리스크형", "연쇄 번개" };

    void Start()
    {
        panelRenderer = GetComponent<PanelRenderer>();
        if (panelRenderer != null)
        {
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }
    }

    void Update()
    {
        UpdateHudInfo();
        CheckStageClear();
        CheckGameOver();
        CheckEscapeKey();
    }

    //UI 로드 콜백
    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        this.root = root;
        startPanel = root.Q<VisualElement>("StartPanel");
        gameOverPanel = root.Q<VisualElement>("GameOverPanel");
        towerBuildPanel = root.Q<VisualElement>("TowerBuildPanel");
        towerManagePanel = root.Q<VisualElement>("TowerManagePanel");
        pauseMenuPanel = root.Q<VisualElement>("PauseMenuPanel");
        augmentPanel = root.Q<VisualElement>("AugmentPanel");
        towerLabPanel = root.Q<VisualElement>("TowerLabPanel");
        waveWaitBar = root.Q<VisualElement>("WaveWaitBar");
        stageLabel = root.Q<Label>("StageLabel");
        waveLabel = root.Q<Label>("WaveLabel");
        enemyLabel = root.Q<Label>("EnemyLabel");
        goldLabel = root.Q<Label>("GoldLabel");
        metaLabel = root.Q<Label>("MetaLabel");
        healthLabel = root.Q<Label>("HealthLabel");
        gameOverInfoLabel = root.Q<Label>("GameOverInfoLabel");
        buildCostLabel = root.Q<Label>("BuildCostLabel");
        labPointsLabel = root.Q<Label>("LabPointsLabel");
        waveWaitLabel = root.Q<Label>("WaveWaitLabel");
        startButton = root.Q<Button>("StartButton");
        restartButton = root.Q<Button>("RestartButton");
        closeBuildButton = root.Q<Button>("CloseBuildButton");
        relocateButton = root.Q<Button>("RelocateButton");
        demolishButton = root.Q<Button>("DemolishButton");
        closeManageButton = root.Q<Button>("CloseManageButton");
        menuButton = root.Q<Button>("MenuButton");
        resumeButton = root.Q<Button>("ResumeButton");
        pauseRestartButton = root.Q<Button>("PauseRestartButton");
        quitButton = root.Q<Button>("QuitButton");
        openLabFromStartBtn = root.Q<Button>("OpenLabFromStartBtn");
        openLabFromOverBtn = root.Q<Button>("OpenLabFromOverBtn");
        closeLabButton = root.Q<Button>("CloseLabButton");
        nextWaveNowButton = root.Q<Button>("NextWaveNowButton");

        RegisterButtonCallbacks();

        if (MainManager.instance != null && MainManager.instance.isGameActive == true)
        {
            if (startPanel != null)
            {
                startPanel.AddToClassList("hidden");
            }
        }
    }

    //버튼 및 배경 클릭 이벤트 등록
    void RegisterButtonCallbacks()
    {
        if (startButton != null)
        {
            startButton.RegisterCallback<ClickEvent>(OnStartButtonClicked);
        }

        if (restartButton != null)
        {
            restartButton.RegisterCallback<ClickEvent>(OnRestartButtonClicked);
        }

        for (int i = 0; i < 8; i++)
        {
            Button towerBtn = root.Q<Button>($"TowerBtn{i}");
            if (towerBtn != null)
            {
                towerBtn.userData = i;
                towerBtn.RegisterCallback<ClickEvent>(OnTowerBuildButtonClicked);
            }
        }

        if (closeBuildButton != null)
        {
            closeBuildButton.RegisterCallback<ClickEvent>(OnCloseMenuClicked);
        }

        if (relocateButton != null)
        {
            relocateButton.RegisterCallback<ClickEvent>(OnRelocateButtonClicked);
        }

        if (demolishButton != null)
        {
            demolishButton.RegisterCallback<ClickEvent>(OnDemolishButtonClicked);
        }

        if (closeManageButton != null)
        {
            closeManageButton.RegisterCallback<ClickEvent>(OnCloseMenuClicked);
        }

        if (towerBuildPanel != null)
        {
            towerBuildPanel.RegisterCallback<ClickEvent>(OnOverlayBackgroundClicked);
        }

        if (towerManagePanel != null)
        {
            towerManagePanel.RegisterCallback<ClickEvent>(OnOverlayBackgroundClicked);
        }

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.RegisterCallback<ClickEvent>(OnPauseBackgroundClicked);
        }

        if (menuButton != null)
        {
            menuButton.RegisterCallback<ClickEvent>(OnMenuButtonClicked);
        }

        if (resumeButton != null)
        {
            resumeButton.RegisterCallback<ClickEvent>(OnResumeButtonClicked);
        }

        if (pauseRestartButton != null)
        {
            pauseRestartButton.RegisterCallback<ClickEvent>(OnRestartButtonClicked);
        }

        if (quitButton != null)
        {
            quitButton.RegisterCallback<ClickEvent>(OnQuitButtonClicked);
        }

        for (int i = 0; i < 3; i++)
        {
            Button cardBtn = root.Q<Button>($"AugmentCard{i}");
            if (cardBtn != null)
            {
                cardBtn.RegisterCallback<ClickEvent>(OnAugmentCardClicked);
            }
        }

        if (openLabFromStartBtn != null)
        {
            openLabFromStartBtn.RegisterCallback<ClickEvent>(OnOpenLabClicked);
        }

        if (openLabFromOverBtn != null)
        {
            openLabFromOverBtn.RegisterCallback<ClickEvent>(OnOpenLabClicked);
        }

        if (closeLabButton != null)
        {
            closeLabButton.RegisterCallback<ClickEvent>(OnCloseLabClicked);
        }

        if (towerLabPanel != null)
        {
            towerLabPanel.RegisterCallback<ClickEvent>(OnLabBackgroundClicked);
        }

        for (int i = 0; i < 8; i++)
        {
            Button labBtn = root.Q<Button>($"LabBtn{i}");
            if (labBtn != null)
            {
                labBtn.userData = i;
                labBtn.RegisterCallback<ClickEvent>(OnLabTowerButtonClicked);
            }
        }

        if (nextWaveNowButton != null)
        {
            nextWaveNowButton.RegisterCallback<ClickEvent>(OnNextWaveNowClicked);
        }
    }

    //ESC 키 입력 감지
    void CheckEscapeKey()
    {
        if (Keyboard.current == null || Keyboard.current.escapeKey.wasPressedThisFrame == false)
        {
            return;
        }

        if (IsTowerMenuOpen() == true)
        {
            CloseAllMenus();
            return;
        }

        if (startPanel != null && startPanel.ClassListContains("hidden") == false)
        {
            return;
        }

        if (gameOverPanel != null && gameOverPanel.ClassListContains("hidden") == false)
        {
            return;
        }

        TogglePauseMenu();
    }

    //타워 메뉴 열림 여부 확인
    bool IsTowerMenuOpen()
    {
        bool buildOpen = towerBuildPanel != null && towerBuildPanel.ClassListContains("hidden") == false;
        bool manageOpen = towerManagePanel != null && towerManagePanel.ClassListContains("hidden") == false;
        return buildOpen || manageOpen;
    }

    //일시정지 메뉴 열기/닫기
    void TogglePauseMenu()
    {
        if (pauseMenuPanel == null)
        {
            return;
        }

        if (pauseMenuPanel.ClassListContains("hidden") == true)
        {
            pauseMenuPanel.RemoveFromClassList("hidden");
            if (MainManager.instance != null)
            {
                MainManager.instance.isGamePaused = true;
            }
            if (towerBuilder != null)
            {
                towerBuilder.isMenuOpen = true;
            }
        }
        else
        {
            ClosePauseMenu();
        }
    }

    //일시정지 메뉴 닫기
    void ClosePauseMenu()
    {
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.AddToClassList("hidden");
        }

        if (MainManager.instance != null)
        {
            MainManager.instance.isGamePaused = false;
        }
        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = false;
        }
    }

    //타워 설치 메뉴 열기
    public void OpenBuildMenu(TowerSlot slot)
    {
        if (towerBuildPanel == null)
        {
            return;
        }

        currentTargetSlot = slot;
        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = true;
            if (buildCostLabel != null)
            {
                buildCostLabel.text = $"설치할 타워 선택 (비용: {towerBuilder.GetFinalTowerCost()}G)";
            }
        }

        RefreshBuildButtons();
        towerBuildPanel.RemoveFromClassList("hidden");
    }

    //해금 상태에 따라 설치 버튼 갱신
    void RefreshBuildButtons()
    {
        if (MainManager.instance == null || root == null)
        {
            return;
        }

        for (int i = 0; i < 8; i++)
        {
            Button towerBtn = root.Q<Button>($"TowerBtn{i}");
            if (towerBtn != null)
            {
                if (MainManager.instance.IsTowerUnlocked(i) == true)
                {
                    towerBtn.SetEnabled(true);
                    towerBtn.RemoveFromClassList("tower-btn-locked");
                    int lv = MainManager.instance.towerLevels[i];
                    towerBtn.text = $"{towerNames[i]} (Lv.{lv})";
                }
                else
                {
                    towerBtn.SetEnabled(false);
                    towerBtn.AddToClassList("tower-btn-locked");
                    towerBtn.text = $"{towerNames[i]}\n(미해금)";
                }
            }
        }
    }

    //타워 관리 메뉴 열기
    public void OpenManageMenu(TowerSlot slot)
    {
        if (towerManagePanel == null)
        {
            return;
        }

        currentTargetSlot = slot;
        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = true;
            if (relocateButton != null)
            {
                relocateButton.text = $"재배치 ({towerBuilder.GetFinalTowerCost()}G)";
            }
            if (demolishButton != null)
            {
                demolishButton.text = $"철거 (+{towerBuilder.refundGold}G)";
            }
        }
        towerManagePanel.RemoveFromClassList("hidden");
    }

    //모든 타워 메뉴 닫기
    void CloseAllMenus()
    {
        if (towerBuildPanel != null)
        {
            towerBuildPanel.AddToClassList("hidden");
        }

        if (towerManagePanel != null)
        {
            towerManagePanel.AddToClassList("hidden");
        }

        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = false;
        }

        currentTargetSlot = null;
    }

    //HUD 텍스트 갱신
    void UpdateHudInfo()
    {
        if (MainManager.instance == null || root == null)
        {
            return;
        }

        if (stageLabel != null)
        {
            stageLabel.text = $"스테이지 {MainManager.instance.currentStage}";
        }

        if (waveLabel != null && waveManager != null)
        {
            waveLabel.text = $"웨이브 {MainManager.instance.currentWave} / {waveManager.maxWavesPerStage}";
        }

        if (enemyLabel != null)
        {
            enemyLabel.text = $"남은 적: {Mathf.Max(0, MainManager.instance.remainingEnemies)}";
        }

        if (goldLabel != null)
        {
            goldLabel.text = $"골드: {MainManager.instance.currentGold}";
        }

        if (metaLabel != null)
        {
            metaLabel.text = $"연구: {MainManager.instance.metaPoints}P";
        }

        if (healthLabel != null)
        {
            healthLabel.text = $"기지 체력: {MainManager.instance.baseHealth}";
        }

        UpdateWaveWaitUI();
    }

    //웨이브 대기 안내 UI 갱신
    void UpdateWaveWaitUI()
    {
        if (waveWaitBar == null || waveManager == null)
        {
            return;
        }

        if (waveManager.IsWaitingNextWave() == true)
        {
            waveWaitBar.RemoveFromClassList("hidden");
            if (waveWaitLabel != null)
            {
                int sec = Mathf.CeilToInt(waveManager.GetRemainingWaveDelay());
                waveWaitLabel.text = $"다음 웨이브까지 {sec}초";
            }
        }
        else
        {
            waveWaitBar.AddToClassList("hidden");
        }
    }

    //게임 오버 화면 표시
    void CheckGameOver()
    {
        if (MainManager.instance == null || gameOverPanel == null)
        {
            return;
        }

        if (MainManager.instance.baseHealth <= 0 && MainManager.instance.isGameActive == false)
        {
            if (gameOverPanel.ClassListContains("hidden") == true)
            {
                CloseAllMenus();
                ClosePauseMenu();
                gameOverPanel.RemoveFromClassList("hidden");
                if (gameOverInfoLabel != null)
                {
                    gameOverInfoLabel.text = $"도달 스테이지: {MainManager.instance.currentStage} | 연구 포인트: {MainManager.instance.metaPoints}P";
                }
            }
        }
    }

    //게임 시작 버튼 클릭
    void OnStartButtonClicked(ClickEvent evt)
    {
        if (startPanel != null)
        {
            startPanel.AddToClassList("hidden");
        }

        if (MainManager.instance != null)
        {
            MainManager.instance.StartGame();
        }

        if (waveManager != null)
        {
            waveManager.StartStage();
        }
    }

    //다시 시작 버튼 클릭
    void OnRestartButtonClicked(ClickEvent evt)
    {
        if (MainManager.instance != null)
        {
            MainManager.instance.RestartGame();
        }
    }

    //타워 설치 버튼 클릭
    void OnTowerBuildButtonClicked(ClickEvent evt)
    {
        Button clickedBtn = evt.currentTarget as Button;
        if (clickedBtn != null && clickedBtn.userData != null)
        {
            int towerIndex = (int)clickedBtn.userData;
            if (towerBuilder != null && currentTargetSlot != null)
            {
                towerBuilder.InstallTowerAtSlot(currentTargetSlot, towerIndex);
            }
        }

        CloseAllMenus();
    }

    //타워 재배치 버튼 클릭
    void OnRelocateButtonClicked(ClickEvent evt)
    {
        if (towerBuilder != null && currentTargetSlot != null)
        {
            towerBuilder.StartRelocate(currentTargetSlot);
        }

        CloseAllMenus();
    }

    //타워 철거 버튼 클릭
    void OnDemolishButtonClicked(ClickEvent evt)
    {
        if (towerBuilder != null && currentTargetSlot != null)
        {
            towerBuilder.DemolishTower(currentTargetSlot);
        }

        CloseAllMenus();
    }

    //메뉴 닫기 버튼 클릭
    void OnCloseMenuClicked(ClickEvent evt)
    {
        CloseAllMenus();
    }

    //타워 메뉴 바깥 배경 클릭 시 닫기
    void OnOverlayBackgroundClicked(ClickEvent evt)
    {
        if (evt.target == evt.currentTarget)
        {
            CloseAllMenus();
        }
    }

    //일시정지 메뉴 바깥 배경 클릭 시 닫기
    void OnPauseBackgroundClicked(ClickEvent evt)
    {
        if (evt.target == evt.currentTarget)
        {
            ClosePauseMenu();
        }
    }

    //우측 상단 햄버거 메뉴 버튼 클릭
    void OnMenuButtonClicked(ClickEvent evt)
    {
        CloseAllMenus();
        TogglePauseMenu();
    }

    //계속하기 버튼 클릭
    void OnResumeButtonClicked(ClickEvent evt)
    {
        ClosePauseMenu();
    }

    //게임 종료 버튼 클릭
    void OnQuitButtonClicked(ClickEvent evt)
    {
        Debug.Log("게임 종료가 호출되었습니다. (빌드된 PC/모바일 앱에서 종료됩니다.)");
        Application.Quit();
    }

    //스테이지 클리어 시 증강 카드 표시
    void CheckStageClear()
    {
        if (MainManager.instance == null || augmentPanel == null)
        {
            return;
        }

        if (MainManager.instance.isStageCleared == false)
        {
            hasShownAugment = false;
            return;
        }

        if (MainManager.instance.isStageCleared == true && hasShownAugment == false)
        {
            hasShownAugment = true;
            ShowAugmentCards();
        }
    }

    //랜덤 3장 증강 카드 배치
    void ShowAugmentCards()
    {
        CloseAllMenus();
        List<int> pool = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        for (int i = 0; i < 3; i++)
        {
            int randIdx = Random.Range(0, pool.Count);
            int augmentId = pool[randIdx];
            pool.RemoveAt(randIdx);

            Button cardBtn = root.Q<Button>($"AugmentCard{i}");
            if (cardBtn != null)
            {
                cardBtn.userData = augmentId;
                cardBtn.text = GetAugmentText(augmentId);
            }
        }

        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = true;
        }
        augmentPanel.RemoveFromClassList("hidden");
    }

    //증강 카드 텍스트 반환
    string GetAugmentText(int augmentId)
    {
        if (augmentId == 0) return "주인공 무력 강화\n\n기본 공격력 +3";
        if (augmentId == 1) return "기동력 강화\n\n이동속도 +1.5";
        if (augmentId == 2) return "전장 기술자\n\n스킬 쿨타임 -0.8초";
        if (augmentId == 3) return "타워 화력 증폭\n\n모든 타워 공격력 +2";
        if (augmentId == 4) return "광학 조준경\n\n모든 타워 사거리 +1.0";
        if (augmentId == 5) return "기지 긴급 수리\n\n기지 체력 +3 회복";
        if (augmentId == 6) return "[고인물] 시스템 해킹\n\n타워 설치/재배치 비용 -3G";
        if (augmentId == 7) return "[하이리스크] 유리대포\n\n타워 공격력 +5\n대신 기지 체력 -3";
        if (augmentId == 8) return "[고인물] 원맨쇼\n\n주인공 공격력 +8, 공속 증가\n대신 타워 공격력 -1";
        if (augmentId == 9) return "황금 자석\n\n처치당 골드 +3G 추가";
        return "영구 오버클럭 회로\n\n모든 타워 공속 +20%";
    }

    //증강 카드 선택 클릭
    void OnAugmentCardClicked(ClickEvent evt)
    {
        Button clickedBtn = evt.currentTarget as Button;
        if (clickedBtn != null && clickedBtn.userData != null)
        {
            int augmentId = (int)clickedBtn.userData;
            if (MainManager.instance != null)
            {
                MainManager.instance.ApplyAugment(augmentId);
            }
        }

        if (augmentPanel != null)
        {
            augmentPanel.AddToClassList("hidden");
        }

        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = false;
        }
    }

    //타워 연구소 열기
    void OnOpenLabClicked(ClickEvent evt)
    {
        if (towerLabPanel == null)
        {
            return;
        }

        RefreshTowerLab();
        towerLabPanel.RemoveFromClassList("hidden");
    }

    //타워 연구소 닫기
    void OnCloseLabClicked(ClickEvent evt)
    {
        if (towerLabPanel != null)
        {
            towerLabPanel.AddToClassList("hidden");
        }
    }

    //타워 연구소 바깥 배경 클릭 시 닫기
    void OnLabBackgroundClicked(ClickEvent evt)
    {
        if (evt.target == evt.currentTarget && towerLabPanel != null)
        {
            towerLabPanel.AddToClassList("hidden");
        }
    }

    //타워 연구소 버튼 클릭 (해금 또는 강화)
    void OnLabTowerButtonClicked(ClickEvent evt)
    {
        Button clickedBtn = evt.currentTarget as Button;
        if (clickedBtn == null || clickedBtn.userData == null || MainManager.instance == null)
        {
            return;
        }

        int towerIndex = (int)clickedBtn.userData;
        if (MainManager.instance.IsTowerUnlocked(towerIndex) == false)
        {
            MainManager.instance.UnlockTower(towerIndex);
        }
        else
        {
            MainManager.instance.UpgradeTower(towerIndex);
        }

        RefreshTowerLab();
    }

    //다음 웨이브 즉시 시작 버튼 클릭
    void OnNextWaveNowClicked(ClickEvent evt)
    {
        if (waveManager != null)
        {
            waveManager.SkipWaveDelay();
        }
    }

    //타워 연구소 UI 갱신
    void RefreshTowerLab()
    {
        if (MainManager.instance == null || root == null)
        {
            return;
        }

        if (labPointsLabel != null)
        {
            labPointsLabel.text = $"보유 연구 포인트: {MainManager.instance.metaPoints}P";
        }

        for (int i = 0; i < 8; i++)
        {
            Button labBtn = root.Q<Button>($"LabBtn{i}");
            if (labBtn != null)
            {
                labBtn.RemoveFromClassList("lab-btn-locked");
                labBtn.RemoveFromClassList("lab-btn-max");

                if (MainManager.instance.IsTowerUnlocked(i) == false)
                {
                    labBtn.AddToClassList("lab-btn-locked");
                    labBtn.text = $"{towerNames[i]}\n[해금: {MainManager.instance.unlockCost}P]";
                }
                else
                {
                    int lv = MainManager.instance.towerLevels[i];
                    if (lv >= MainManager.instance.maxTowerLevel)
                    {
                        labBtn.AddToClassList("lab-btn-max");
                        labBtn.text = $"{towerNames[i]} (Lv.{lv})\n[최대 강화 완료]";
                    }
                    else
                    {
                        int nextCost = MainManager.instance.GetTowerUpgradeCost(i);
                        labBtn.text = $"{towerNames[i]} (Lv.{lv}/{MainManager.instance.maxTowerLevel})\n[강화: {nextCost}P]";
                    }
                }
            }
        }
    }
}
