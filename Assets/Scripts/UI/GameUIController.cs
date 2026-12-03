using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

//인게임 HUD, 미니맵, 일시정지 및 승패/해금 UI 총괄 컨트롤러
public class GameUIController : MonoBehaviour
{
    public WaveManager waveManager;
    public TowerBuilder towerBuilder;
    public RenderTexture minimapTexture;
    PanelRenderer panelRenderer;
    Camera mainCamera;
    CameraController cameraController;
    PlayerSkills playerSkills;
    TowerMenuUI towerMenuUI = new TowerMenuUI();
    AugmentAndLabUI augmentAndLabUI = new AugmentAndLabUI();
    VisualElement root;
    VisualElement startPanel;
    VisualElement gameOverPanel;
    VisualElement gameClearPanel;
    VisualElement unlockPanel;
    VisualElement pauseMenuPanel;
    VisualElement augmentPanel;
    VisualElement towerLabPanel;
    VisualElement waveWaitBar;
    VisualElement portalGuideBar;
    VisualElement minimapDisplay;
    VisualElement topLeftHud;
    VisualElement minimapFrame;
    VisualElement skillBar;
    Label stageLabel;
    Label waveLabel;
    Label enemyLabel;
    Label goldLabel;
    Label healthLabel;
    Label gameOverInfoLabel;
    Label gameClearInfoLabel;
    Label waveWaitLabel;
    Label portalGuideLabel;
    Label skillQLabel;
    Label skillSpaceLabel;
    Label skillELabel;
    Button startButton;
    Button restartButton;
    Button clearRestartButton;
    Button closeUnlockButton;
    Button menuButton;
    Button resumeButton;
    Button pauseRestartButton;
    Button pauseToTitleButton;
    Button overToTitleButton;
    Button quitButton;
    Button openLabFromStartBtn;
    Button openLabFromOverBtn;
    Button nextWaveNowButton;
    bool hasShownGameClear;

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera != null)
        {
            cameraController = mainCamera.GetComponent<CameraController>();
        }
        playerSkills = FindFirstObjectByType<PlayerSkills>();

        panelRenderer = GetComponent<PanelRenderer>();
        if (panelRenderer != null)
        {
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }
    }

    void Update()
    {
        UpdateHudInfo();
        towerMenuUI.Update();
        augmentAndLabUI.CheckStageClear();
        CheckGameClear();
        CheckGameOver();
        CheckEscapeKey();
    }

    //UI 로드 콜백
    void OnUIReload(PanelRenderer renderer, VisualElement rootElement, int version)
    {
        root = rootElement;
        startPanel = root.Q<VisualElement>("StartPanel");
        gameOverPanel = root.Q<VisualElement>("GameOverPanel");
        gameClearPanel = root.Q<VisualElement>("GameClearPanel");
        unlockPanel = root.Q<VisualElement>("UnlockPanel");
        pauseMenuPanel = root.Q<VisualElement>("PauseMenuPanel");
        augmentPanel = root.Q<VisualElement>("AugmentPanel");
        towerLabPanel = root.Q<VisualElement>("TowerLabPanel");
        waveWaitBar = root.Q<VisualElement>("WaveWaitBar");
        portalGuideBar = root.Q<VisualElement>("PortalGuideBar");
        minimapDisplay = root.Q<VisualElement>("MinimapDisplay");
        topLeftHud = root.Q<VisualElement>("TopLeftHud");
        minimapFrame = root.Q<VisualElement>("MinimapFrame");
        skillBar = root.Q<VisualElement>("SkillBar");

        VisualElement topArea = root.Q<VisualElement>(className: "top-area");
        VisualElement rootContainer = root.Q<VisualElement>("RootContainer");
        VisualElement topHudRow = root.Q<VisualElement>("TopHudRow");
        VisualElement topRightHud = root.Q<VisualElement>("TopRightHud");
        root.pickingMode = PickingMode.Ignore;
        if (rootContainer != null)
        {
            rootContainer.pickingMode = PickingMode.Ignore;
        }
        if (topArea != null)
        {
            topArea.pickingMode = PickingMode.Ignore;
        }
        if (topHudRow != null)
        {
            topHudRow.pickingMode = PickingMode.Ignore;
        }
        if (topRightHud != null)
        {
            topRightHud.pickingMode = PickingMode.Ignore;
        }
        if (skillBar != null)
        {
            skillBar.pickingMode = PickingMode.Ignore;
        }

        stageLabel = root.Q<Label>("StageLabel");
        waveLabel = root.Q<Label>("WaveLabel");
        enemyLabel = root.Q<Label>("EnemyLabel");
        goldLabel = root.Q<Label>("GoldLabel");
        healthLabel = root.Q<Label>("HealthLabel");
        gameOverInfoLabel = root.Q<Label>("GameOverInfoLabel");
        gameClearInfoLabel = root.Q<Label>("GameClearInfoLabel");
        waveWaitLabel = root.Q<Label>("WaveWaitLabel");
        portalGuideLabel = root.Q<Label>("PortalGuideLabel");
        skillQLabel = root.Q<Label>("SkillQLabel");
        skillSpaceLabel = root.Q<Label>("SkillSpaceLabel");
        skillELabel = root.Q<Label>("SkillELabel");
        if (portalGuideBar != null)
        {
            portalGuideBar.pickingMode = PickingMode.Ignore;
        }
        if (portalGuideLabel != null)
        {
            portalGuideLabel.pickingMode = PickingMode.Ignore;
        }

        startButton = root.Q<Button>("StartButton");
        restartButton = root.Q<Button>("RestartButton");
        clearRestartButton = root.Q<Button>("ClearRestartButton");
        closeUnlockButton = root.Q<Button>("CloseUnlockButton");
        menuButton = root.Q<Button>("MenuButton");
        resumeButton = root.Q<Button>("ResumeButton");
        pauseRestartButton = root.Q<Button>("PauseRestartButton");
        pauseToTitleButton = root.Q<Button>("PauseToTitleButton");
        overToTitleButton = root.Q<Button>("OverToTitleButton");
        quitButton = root.Q<Button>("QuitButton");
        openLabFromStartBtn = root.Q<Button>("OpenLabFromStartBtn");
        openLabFromOverBtn = root.Q<Button>("OpenLabFromOverBtn");
        nextWaveNowButton = root.Q<Button>("NextWaveNowButton");

        towerMenuUI.Init(root, towerBuilder, mainCamera);
        augmentAndLabUI.Init(root, towerBuilder, towerMenuUI);
        RegisterButtonCallbacks();
        SetupMinimap();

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
        if (clearRestartButton != null)
        {
            clearRestartButton.RegisterCallback<ClickEvent>(OnReturnToTitleNoSaveClicked);
        }
        if (closeUnlockButton != null)
        {
            closeUnlockButton.RegisterCallback<ClickEvent>(OnCloseUnlockClicked);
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
        if (pauseToTitleButton != null)
        {
            pauseToTitleButton.RegisterCallback<ClickEvent>(OnPauseToTitleClicked);
        }
        if (overToTitleButton != null)
        {
            overToTitleButton.RegisterCallback<ClickEvent>(OnReturnToTitleNoSaveClicked);
        }
        if (quitButton != null)
        {
            quitButton.RegisterCallback<ClickEvent>(OnQuitButtonClicked);
        }
        if (openLabFromStartBtn != null)
        {
            openLabFromStartBtn.RegisterCallback<ClickEvent>(OnOpenLabClicked);
        }
        if (openLabFromOverBtn != null)
        {
            openLabFromOverBtn.RegisterCallback<ClickEvent>(OnOpenLabClicked);
        }
        if (nextWaveNowButton != null)
        {
            nextWaveNowButton.RegisterCallback<ClickEvent>(OnNextWaveNowClicked);
        }
    }

    //타워 설치 메뉴 열기 (TowerBuilder 호출용)
    public void OpenBuildMenu(Vector3Int cellPos)
    {
        towerMenuUI.OpenBuildMenu(cellPos);
    }

    //타워 관리 메뉴 열기 (TowerBuilder 호출용)
    public void OpenManageMenu(Vector3Int cellPos, GameObject towerObj)
    {
        towerMenuUI.OpenManageMenu(cellPos, towerObj);
    }

    //타워 메뉴 열림 여부 확인
    public bool IsTowerMenuOpen()
    {
        return towerMenuUI.IsTowerMenuOpen();
    }

    //마우스가 클릭 가능한 UI 위에 있는지 확인
    public bool IsPointerOverUI()
    {
        if (root == null || root.panel == null || Mouse.current == null)
        {
            return false;
        }

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 topOriginPos = new Vector2(screenPos.x, Screen.height - screenPos.y);
        Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(root.panel, topOriginPos);

        if (IsPanelPosOverElement(panelPos, topLeftHud) == true ||
            IsPanelPosOverElement(panelPos, minimapFrame) == true ||
            IsPanelPosOverElement(panelPos, menuButton) == true ||
            IsPanelPosOverElement(panelPos, waveWaitBar) == true ||
            IsPanelPosOverElement(panelPos, skillBar) == true)
        {
            return true;
        }

        if (IsPanelPosOverElement(panelPos, startPanel) == true ||
            IsPanelPosOverElement(panelPos, gameOverPanel) == true ||
            IsPanelPosOverElement(panelPos, gameClearPanel) == true ||
            IsPanelPosOverElement(panelPos, unlockPanel) == true ||
            IsPanelPosOverElement(panelPos, pauseMenuPanel) == true ||
            IsPanelPosOverElement(panelPos, augmentPanel) == true ||
            IsPanelPosOverElement(panelPos, towerLabPanel) == true)
        {
            return true;
        }

        return false;
    }

    //특정 UI 요소가 화면에 표시 중이고 포인터가 그 위에 있는지 확인
    bool IsPanelPosOverElement(Vector2 panelPos, VisualElement element)
    {
        if (element == null || element.ClassListContains("hidden") == true)
        {
            return false;
        }

        if (element.resolvedStyle.display == DisplayStyle.None)
        {
            return false;
        }

        return element.worldBound.Contains(panelPos);
    }

    //ESC 키 입력 감지
    void CheckEscapeKey()
    {
        if (Keyboard.current == null || Keyboard.current.escapeKey.wasPressedThisFrame == false)
        {
            return;
        }

        if (towerMenuUI.IsTowerMenuOpen() == true)
        {
            towerMenuUI.CloseAllMenus();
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
        if (gameClearPanel != null && gameClearPanel.ClassListContains("hidden") == false)
        {
            return;
        }

        TogglePauseMenu();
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

    //HUD 텍스트 갱신
    void UpdateHudInfo()
    {
        if (MainManager.instance == null || root == null)
        {
            return;
        }

        if (stageLabel != null)
        {
            stageLabel.text = $"스테이지 {MainManager.instance.currentStage} / {MainManager.instance.maxStages}";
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
        if (healthLabel != null)
        {
            healthLabel.text = $"체력: {MainManager.instance.baseHealth}";
        }

        UpdateWaveWaitUI();
        UpdatePortalGuideUI();
        UpdateSkillCooldownUI();
    }

    //스킬 쿨타임 UI 갱신
    void UpdateSkillCooldownUI()
    {
        if (playerSkills == null)
        {
            playerSkills = FindFirstObjectByType<PlayerSkills>();
        }
        if (playerSkills == null)
        {
            return;
        }

        if (skillQLabel != null)
        {
            float qRem = playerSkills.GetRemainingCooldown(0);
            if (qRem > 0.05f)
            {
                skillQLabel.text = $"[Q]\n{Mathf.CeilToInt(qRem)}s";
            }
            else
            {
                skillQLabel.text = "[Q]\n칙령";
            }
        }

        if (skillSpaceLabel != null)
        {
            float wRem = playerSkills.GetRemainingCooldown(1);
            if (wRem > 0.05f)
            {
                skillSpaceLabel.text = $"[Space]\n{Mathf.CeilToInt(wRem)}s";
            }
            else
            {
                skillSpaceLabel.text = "[Space]\n넉백";
            }
        }

        if (skillELabel != null)
        {
            float eRem = playerSkills.GetRemainingCooldown(2);
            if (eRem > 0.05f)
            {
                skillELabel.text = $"[E]\n{Mathf.CeilToInt(eRem)}s";
            }
            else
            {
                skillELabel.text = "[E]\n스턴";
            }
        }
    }

    //미니맵 카메라 및 RenderTexture 자동 연결
    void SetupMinimap()
    {
        if (minimapDisplay == null)
        {
            return;
        }

        if (minimapTexture == null)
        {
            minimapTexture = new RenderTexture(256, 160, 16);
            minimapTexture.name = "RuntimeMinimapRT";
            minimapTexture.Create();
        }

        GameObject existingCamObj = GameObject.Find("MinimapCamera");
        Camera minimapCam = null;
        if (existingCamObj != null)
        {
            minimapCam = existingCamObj.GetComponent<Camera>();
        }
        else
        {
            GameObject camObj = new GameObject("MinimapCamera");
            minimapCam = camObj.AddComponent<Camera>();
            minimapCam.orthographic = true;
            minimapCam.clearFlags = CameraClearFlags.SolidColor;
            minimapCam.backgroundColor = new Color(0.08f, 0.1f, 0.15f, 1f);
            minimapCam.depth = -5f;

            SpriteRenderer[] renderers = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
            Bounds mapBounds = new Bounds(Vector3.zero, new Vector3(24f, 14f, 1f));
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].gameObject.name.Contains("Map_Base") == true)
                {
                    mapBounds = renderers[i].bounds;
                    break;
                }
            }

            camObj.transform.position = new Vector3(mapBounds.center.x, mapBounds.center.y, -10f);
            minimapCam.orthographicSize = mapBounds.extents.y;
        }

        if (minimapCam != null)
        {
            minimapCam.targetTexture = minimapTexture;
            minimapDisplay.style.backgroundImage = new StyleBackground(Background.FromRenderTexture(minimapTexture));
        }
    }

    //포탈 방향 안내 UI 갱신
    void UpdatePortalGuideUI()
    {
        if (portalGuideBar == null || waveManager == null)
        {
            return;
        }

        if (waveManager.portalObject == null || waveManager.portalObject.activeInHierarchy == false)
        {
            portalGuideBar.AddToClassList("hidden");
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        if (cameraController == null && mainCamera != null)
        {
            cameraController = mainCamera.GetComponent<CameraController>();
        }

        if (mainCamera != null)
        {
            Vector3 vp = mainCamera.WorldToViewportPoint(waveManager.portalObject.transform.position);
            if (vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f)
            {
                portalGuideBar.AddToClassList("hidden");
                return;
            }
        }

        if (cameraController != null && cameraController.useBounds == true)
        {
            if (cameraController.transform.position.x >= cameraController.maxX - 0.05f)
            {
                portalGuideBar.AddToClassList("hidden");
                return;
            }
        }

        portalGuideBar.RemoveFromClassList("hidden");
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

    //게임 클리어 화면 표시
    void CheckGameClear()
    {
        if (MainManager.instance == null || gameClearPanel == null)
        {
            return;
        }

        if (MainManager.instance.isGameClear == true && hasShownGameClear == false)
        {
            hasShownGameClear = true;
            towerMenuUI.CloseAllMenus();
            ClosePauseMenu();
            gameClearPanel.RemoveFromClassList("hidden");
            if (gameClearInfoLabel != null)
            {
                gameClearInfoLabel.text = $"스테이지 {MainManager.instance.maxStages} 모두 클리어! (누적 플레이: {MainManager.instance.totalGamesPlayed}판)";
            }
            CheckKnightUnlockPopup();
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
                towerMenuUI.CloseAllMenus();
                ClosePauseMenu();
                gameOverPanel.RemoveFromClassList("hidden");
                if (gameOverInfoLabel != null)
                {
                    gameOverInfoLabel.text = $"도달 스테이지: {MainManager.instance.currentStage} | 누적 플레이: {MainManager.instance.totalGamesPlayed}판";
                }
                CheckKnightUnlockPopup();
            }
        }
    }

    //1판 플레이 후 나이트 타워 해금 팝업 확인
    void CheckKnightUnlockPopup()
    {
        if (MainManager.instance == null || unlockPanel == null)
        {
            return;
        }

        if (MainManager.instance.justUnlockedKnight == true)
        {
            MainManager.instance.justUnlockedKnight = false;
            unlockPanel.RemoveFromClassList("hidden");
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

    //일시정지 메뉴 -> 메인 화면으로 (진행 저장 O)
    void OnPauseToTitleClicked(ClickEvent evt)
    {
        if (MainManager.instance != null)
        {
            MainManager.instance.ReturnToTitle(true);
        }
    }

    //클리어/게임오버 -> 메인 화면으로 (진행 저장 X)
    void OnReturnToTitleNoSaveClicked(ClickEvent evt)
    {
        if (MainManager.instance != null)
        {
            MainManager.instance.ReturnToTitle(false);
        }
    }

    //해금 알림 창 닫기 클릭
    void OnCloseUnlockClicked(ClickEvent evt)
    {
        if (unlockPanel != null)
        {
            unlockPanel.AddToClassList("hidden");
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
        TogglePauseMenu();
    }

    //일시정지 계속하기 버튼 클릭
    void OnResumeButtonClicked(ClickEvent evt)
    {
        ClosePauseMenu();
    }

    //게임 종료 버튼 클릭
    void OnQuitButtonClicked(ClickEvent evt)
    {
        Application.Quit();
    }

    //타워 해금 현황 창 열기
    void OnOpenLabClicked(ClickEvent evt)
    {
        augmentAndLabUI.OpenLab();
    }

    //다음 웨이브 즉시 시작 버튼 클릭
    void OnNextWaveNowClicked(ClickEvent evt)
    {
        if (waveManager != null)
        {
            waveManager.SkipWaveDelay();
        }
    }
}
