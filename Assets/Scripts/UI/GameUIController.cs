using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

//인게임 UI 총괄 및 일시정지/승패/해금 팝업 컨트롤러
public class GameUIController : MonoBehaviour
{
    public WaveManager waveManager;
    public TowerBuilder towerBuilder;
    PanelRenderer panelRenderer;
    Camera mainCamera;
    CameraController cameraController;
    PlayerSkills playerSkills;
    GameHudUI gameHudUI = new GameHudUI();
    TowerMenuUI towerMenuUI = new TowerMenuUI();
    AugmentAndLabUI augmentAndLabUI = new AugmentAndLabUI();
    DebugBalanceUI debugBalanceUI = new DebugBalanceUI();
    VisualElement root;
    VisualElement startPanel;
    VisualElement gameOverPanel;
    VisualElement gameClearPanel;
    VisualElement unlockPanel;
    VisualElement pauseMenuPanel;
    VisualElement augmentPanel;
    VisualElement towerLabPanel;
    VisualElement debugBalancePanel;
    VisualElement waveWaitBar;
    VisualElement topLeftHud;
    VisualElement skillBar;
    Label gameOverInfoLabel;
    Label gameClearInfoLabel;
    Button startButton;
    Button restartButton;
    Button clearRestartButton;
    Button closeUnlockButton;
    Button menuButton;
    Button debugButton;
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
        gameHudUI.Update();
        towerMenuUI.Update();
        augmentAndLabUI.CheckStageClear();
        CheckGameClear();
        CheckGameOver();
        CheckEscapeKey();
        CheckDebugKey();
    }

    //F1 키로 디버그 밸런스 창 토글
    void CheckDebugKey()
    {
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame == true)
        {
            debugBalanceUI.TogglePanel();
        }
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
        debugBalancePanel = root.Q<VisualElement>("DebugBalancePanel");
        waveWaitBar = root.Q<VisualElement>("WaveWaitBar");
        topLeftHud = root.Q<VisualElement>("TopLeftHud");
        skillBar = root.Q<VisualElement>("SkillBar");

        SetNonBlockingContainers();

        gameOverInfoLabel = root.Q<Label>("GameOverInfoLabel");
        gameClearInfoLabel = root.Q<Label>("GameClearInfoLabel");
        startButton = root.Q<Button>("StartButton");
        restartButton = root.Q<Button>("RestartButton");
        clearRestartButton = root.Q<Button>("ClearRestartButton");
        closeUnlockButton = root.Q<Button>("CloseUnlockButton");
        menuButton = root.Q<Button>("MenuButton");
        debugButton = root.Q<Button>("DebugButton");
        resumeButton = root.Q<Button>("ResumeButton");
        pauseRestartButton = root.Q<Button>("PauseRestartButton");
        pauseToTitleButton = root.Q<Button>("PauseToTitleButton");
        overToTitleButton = root.Q<Button>("OverToTitleButton");
        quitButton = root.Q<Button>("QuitButton");
        openLabFromStartBtn = root.Q<Button>("OpenLabFromStartBtn");
        openLabFromOverBtn = root.Q<Button>("OpenLabFromOverBtn");
        nextWaveNowButton = root.Q<Button>("NextWaveNowButton");

        gameHudUI.Init(root, waveManager, mainCamera, cameraController, playerSkills, towerBuilder);
        towerMenuUI.Init(root, towerBuilder, mainCamera);
        augmentAndLabUI.Init(root, towerBuilder, towerMenuUI);
        debugBalanceUI.Init(root);
        RegisterButtonCallbacks();

        if (MainManager.instance != null && MainManager.instance.isGameActive == true)
        {
            if (startPanel != null)
            {
                startPanel.AddToClassList("hidden");
            }
        }
    }

    //빈 레이아웃 컨테이너가 맵 클릭을 막지 않도록 PickingMode.Ignore 설정
    void SetNonBlockingContainers()
    {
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
        if (debugButton != null)
        {
            debugButton.RegisterCallback<ClickEvent>(OnDebugButtonClicked);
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
            IsPanelPosOverElement(panelPos, debugButton) == true ||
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
            IsPanelPosOverElement(panelPos, towerLabPanel) == true ||
            IsPanelPosOverElement(panelPos, debugBalancePanel) == true)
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

    //디버그 밸런스 버튼 클릭
    void OnDebugButtonClicked(ClickEvent evt)
    {
        debugBalanceUI.TogglePanel();
    }

    //일시정지 계속하기 버튼 클릭
    void OnResumeButtonClicked(ClickEvent evt)
    {
        ClosePauseMenu();
    }

    //게임 종료 버튼 클릭
    void OnQuitButtonClicked(ClickEvent evt)
    {
        // Application.Quit(); //빌드 이후 끌때 사용
        UnityEditor.EditorApplication.ExitPlaymode(); //유니티 플레이모드에서 사용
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
