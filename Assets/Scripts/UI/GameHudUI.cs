using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

//인게임 상단/하단 HUD, 미니맵, 스킬 쿨타임 및 포탈 안내 UI 담당
public class GameHudUI
{
    VisualElement root;
    WaveManager waveManager;
    Camera mainCamera;
    CameraController cameraController;
    PlayerSkills playerSkills;
    PlayerController playerController;
    TowerBuilder towerBuilder;
    VisualElement waveWaitBar;
    VisualElement portalGuideBar;
    VisualElement skillTooltipBox;
    VisualElement autoToggleBox;
    VisualElement playerMoveTutorial;
    VisualElement skillTutorialArrow;
    VisualElement tileTutorialArrow;
    Label skillTooltipTitle;
    Label skillTooltipDesc;
    Label waveLabel;
    Label goldLabel;
    Label healthLabel;
    Label waveWaitLabel;
    Label skillQLabel;
    Label skillSpaceLabel;
    Label skillELabel;
    Label autoToggleLabel;
    bool lastAutoState;
    int lastWave = -1;
    int lastGold = -1;
    int lastHealth = -1;
    int lastWaveSec = -1;
    int lastQSec = -2;
    int lastWSec = -2;
    int lastESec = -2;
    bool tutorialStarted;
    bool playerHintHidden;
    bool skillTutorialDone;
    bool tileTutorialDone;
    bool blinkState;
    bool hasTutorialTilePos;
    float tutorialTimer;
    float blinkTimer;
    Vector3 tutorialTileWorldPos;
    List<string> skillTitles = new List<string> { "왕의 칙령 [Q]", "진형 압축 넉백 [Space]", "서리 스턴 다트 [E]", "자동 전투 [AUTO]" };
    List<string> skillDescs = new List<string>
    {
        "주변 아군 타워를 5초간 오버클럭하여 공속과 사거리를 2배로 높입니다.",
        "주변 적들을 마우스 커서 방향으로 강하게 밀쳐내 진형을 압축합니다.",
        "마우스 커서 위치 반경의 적들을 2.5초간 빙결시켜 정지시킵니다.",
        "가장 가까운 적을 자동으로 추적해 기본 공격합니다. (스테이지 종료 시 해제)"
    };

    //UI 요소 연결 및 초기화
    public void Init(VisualElement rootElement, WaveManager waveMgr, Camera cam, CameraController camCtrl, PlayerSkills skills, TowerBuilder builder)
    {
        root = rootElement;
        waveManager = waveMgr;
        mainCamera = cam;
        cameraController = camCtrl;
        playerSkills = skills;
        towerBuilder = builder;

        waveWaitBar = root.Q<VisualElement>("WaveWaitBar");
        portalGuideBar = root.Q<VisualElement>("PortalGuideBar");
        skillTooltipBox = root.Q<VisualElement>("SkillTooltipBox");
        playerMoveTutorial = root.Q<VisualElement>("PlayerMoveTutorial");
        skillTutorialArrow = root.Q<VisualElement>("SkillTutorialArrow");
        tileTutorialArrow = root.Q<VisualElement>("TileTutorialArrow");
        skillTooltipTitle = root.Q<Label>("SkillTooltipTitle");
        skillTooltipDesc = root.Q<Label>("SkillTooltipDesc");
        waveLabel = root.Q<Label>("WaveLabel");
        goldLabel = root.Q<Label>("GoldLabel");
        healthLabel = root.Q<Label>("HealthLabel");
        waveWaitLabel = root.Q<Label>("WaveWaitLabel");
        skillQLabel = root.Q<Label>("SkillQLabel");
        skillSpaceLabel = root.Q<Label>("SkillSpaceLabel");
        skillELabel = root.Q<Label>("SkillELabel");
        autoToggleBox = root.Q<VisualElement>("AutoToggleBox");
        autoToggleLabel = root.Q<Label>("AutoToggleLabel");
        playerController = Object.FindAnyObjectByType<PlayerController>();

        VisualElement skillArea = root.Q<VisualElement>("SkillArea");
        if (skillArea != null)
        {
            skillArea.pickingMode = PickingMode.Ignore;
        }
        if (skillTooltipBox != null)
        {
            skillTooltipBox.pickingMode = PickingMode.Ignore;
        }

        RegisterSkillHover("SkillQBox", 0);
        RegisterSkillHover("SkillSpaceBox", 1);
        RegisterSkillHover("SkillEBox", 2);
        RegisterSkillHover("AutoToggleBox", 3);

        if (autoToggleBox != null)
        {
            autoToggleBox.RegisterCallback<ClickEvent>(evt =>
            {
                if (playerController == null)
                {
                    playerController = Object.FindAnyObjectByType<PlayerController>();
                }
                if (playerController != null)
                {
                    playerController.ToggleAutoMode();
                    UpdateAutoToggleUI();
                }
            });
        }

        Label portalGuideLabel = root.Q<Label>("PortalGuideLabel");
        if (portalGuideBar != null)
        {
            portalGuideBar.pickingMode = PickingMode.Ignore;
        }
        if (portalGuideLabel != null)
        {
            portalGuideLabel.pickingMode = PickingMode.Ignore;
        }
        if (playerMoveTutorial != null)
        {
            playerMoveTutorial.pickingMode = PickingMode.Ignore;
        }
        if (skillTutorialArrow != null)
        {
            skillTutorialArrow.pickingMode = PickingMode.Ignore;
        }
        if (tileTutorialArrow != null)
        {
            tileTutorialArrow.pickingMode = PickingMode.Ignore;
        }
    }

    //하단 스킬 박스 호버 이벤트 등록
    void RegisterSkillHover(string boxName, int skillIndex)
    {
        VisualElement box = root.Q<VisualElement>(boxName);
        if (box != null)
        {
            box.userData = skillIndex;
            box.RegisterCallback<PointerEnterEvent>(OnSkillHoverEnter);
            box.RegisterCallback<PointerLeaveEvent>(OnSkillHoverLeave);
        }
    }

    //스킬 박스 마우스 호버 시 설명 표시
    void OnSkillHoverEnter(PointerEnterEvent evt)
    {
        if (skillTutorialDone == false && skillTutorialArrow != null)
        {
            skillTutorialDone = true;
            skillTutorialArrow.AddToClassList("hidden");
        }

        VisualElement box = evt.currentTarget as VisualElement;
        if (box == null || box.userData == null || skillTooltipBox == null)
        {
            return;
        }

        int idx = (int)box.userData;
        if (skillTooltipTitle != null && idx >= 0 && idx < skillTitles.Count)
        {
            skillTooltipTitle.text = skillTitles[idx];
        }
        if (skillTooltipDesc != null && idx >= 0 && idx < skillDescs.Count)
        {
            skillTooltipDesc.text = skillDescs[idx];
        }
        skillTooltipBox.RemoveFromClassList("hidden");
    }

    //스킬 박스에서 마우스가 벗어나면 설명 숨김
    void OnSkillHoverLeave(PointerLeaveEvent evt)
    {
        if (skillTooltipBox != null)
        {
            skillTooltipBox.AddToClassList("hidden");
        }
    }

    //매 프레임 HUD 정보 갱신
    public void Update()
    {
        if (MainManager.instance == null || root == null)
        {
            return;
        }

        if (waveLabel != null && waveManager != null && lastWave != MainManager.instance.currentWave)
        {
            lastWave = MainManager.instance.currentWave;
            waveLabel.text = $"웨이브 {lastWave} / {waveManager.maxWavesPerStage}";
        }
        if (goldLabel != null && lastGold != MainManager.instance.currentGold)
        {
            lastGold = MainManager.instance.currentGold;
            goldLabel.text = $"골드: {lastGold}";
        }
        if (healthLabel != null && lastHealth != MainManager.instance.baseHealth)
        {
            lastHealth = MainManager.instance.baseHealth;
            healthLabel.text = $"체력: {lastHealth}";
        }

        UpdateWaveWaitUI();
        UpdatePortalGuideUI();
        UpdateSkillCooldownUI();
        UpdateAutoToggleUI();
        UpdateStage1Tutorial();
    }

    //스테이지 1 튜토리얼 안내 (이동 3초 + 스킬/타일 깜빡임 화살표)
    void UpdateStage1Tutorial()
    {
        if (MainManager.instance == null || MainManager.instance.currentStage != 1 || MainManager.instance.IsGameStopped() == true)
        {
            return;
        }

        if (tutorialStarted == false)
        {
            tutorialStarted = true;
            tutorialTimer = 0f;
            FindTutorialTileWorldPos();

            if (playerMoveTutorial != null)
            {
                playerMoveTutorial.RemoveFromClassList("hidden");
                playerMoveTutorial.AddToClassList("tutorial-player-hint-show");
            }
            if (skillTutorialArrow != null)
            {
                skillTutorialArrow.RemoveFromClassList("hidden");
            }
            if (tileTutorialArrow != null && hasTutorialTilePos == true)
            {
                tileTutorialArrow.RemoveFromClassList("hidden");
            }
        }

        tutorialTimer += Time.deltaTime;
        blinkTimer += Time.deltaTime;
        if (blinkTimer >= 0.5f)
        {
            blinkTimer = 0f;
            blinkState = !blinkState;
            if (skillTutorialArrow != null && skillTutorialDone == false)
            {
                skillTutorialArrow.EnableInClassList("tutorial-arrow-blink", blinkState);
            }
            if (tileTutorialArrow != null && tileTutorialDone == false)
            {
                tileTutorialArrow.EnableInClassList("tutorial-arrow-blink", blinkState);
            }
        }

        if (playerHintHidden == false && playerMoveTutorial != null)
        {
            if (PlayerController.playerTransform != null)
            {
                PositionElementAtWorld(playerMoveTutorial, PlayerController.playerTransform.position + new Vector3(0f, 1.15f, 0f));
            }
            if (tutorialTimer >= 3.0f)
            {
                playerMoveTutorial.RemoveFromClassList("tutorial-player-hint-show");
            }
            if (tutorialTimer >= 3.5f)
            {
                playerHintHidden = true;
                playerMoveTutorial.AddToClassList("hidden");
            }
        }

        if (skillTutorialDone == false && skillTutorialArrow != null)
        {
            bool usedSkill = Keyboard.current != null && (Keyboard.current.qKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame);
            if (usedSkill == true || tutorialTimer >= 12f)
            {
                skillTutorialDone = true;
                skillTutorialArrow.AddToClassList("hidden");
            }
        }

        if (tileTutorialDone == false && tileTutorialArrow != null)
        {
            if (hasTutorialTilePos == true)
            {
                PositionElementAtWorld(tileTutorialArrow, tutorialTileWorldPos + new Vector3(0f, 0.7f, 0f));
            }
            bool clickedOrBuiltTower = towerBuilder != null && (towerBuilder.isMenuOpen == true || towerBuilder.placedTowers.Count > 0);
            if (clickedOrBuiltTower == true || hasTutorialTilePos == false || tutorialTimer >= 15f)
            {
                tileTutorialDone = true;
                tileTutorialArrow.AddToClassList("hidden");
            }
        }
    }

    //튜토리얼용 설치 가능 타워 타일 1개 탐색
    void FindTutorialTileWorldPos()
    {
        if (towerBuilder == null || towerBuilder.buildable == null)
        {
            return;
        }

        Tilemap tm = towerBuilder.buildable;
        BoundsInt bounds = tm.cellBounds;
        float bestDist = float.MaxValue;
        Vector3 refPos = PlayerController.playerTransform != null ? PlayerController.playerTransform.position : Vector3.zero;

        foreach (Vector3Int cell in bounds.allPositionsWithin)
        {
            if (tm.HasTile(cell) == true)
            {
                Vector3 center = tm.GetCellCenterWorld(cell);
                float dist = Vector2.Distance(refPos, center);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    tutorialTileWorldPos = center;
                    hasTutorialTilePos = true;
                }
            }
        }
    }

    //월드 좌표를 UI Toolkit 패널 좌표로 변환하여 배치
    void PositionElementAtWorld(VisualElement element, Vector3 worldPos)
    {
        if (element == null || root == null || root.panel == null)
        {
            return;
        }
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        if (mainCamera == null)
        {
            return;
        }

        Vector2 panelPos = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, worldPos, mainCamera);
        float w = element.resolvedStyle.width;
        float h = element.resolvedStyle.height;
        if (float.IsNaN(w) == true || w <= 0f) w = 180f;
        if (float.IsNaN(h) == true || h <= 0f) h = 36f;

        element.style.left = panelPos.x - w * 0.5f;
        element.style.top = panelPos.y - h;
    }

    //스킬 쿨타임 UI 갱신
    void UpdateSkillCooldownUI()
    {
        if (playerSkills == null)
        {
            playerSkills = Object.FindAnyObjectByType<PlayerSkills>();
        }
        if (playerSkills == null)
        {
            return;
        }

        if (skillQLabel != null)
        {
            float qRem = playerSkills.GetRemainingCooldown(0);
            int qSec = 0;
            if (qRem > 0.05f)
            {
                qSec = Mathf.CeilToInt(qRem);
            }
            if (lastQSec != qSec)
            {
                lastQSec = qSec;
                if (qSec > 0)
                {
                    skillQLabel.text = $"Q\n{qSec}s";
                }
                else
                {
                    skillQLabel.text = "Q\n타워강화";
                }
            }
        }

        if (skillSpaceLabel != null)
        {
            float wRem = playerSkills.GetRemainingCooldown(1);
            int wSec = 0;
            if (wRem > 0.05f)
            {
                wSec = Mathf.CeilToInt(wRem);
            }
            if (lastWSec != wSec)
            {
                lastWSec = wSec;
                if (wSec > 0)
                {
                    skillSpaceLabel.text = $"Space\n{wSec}s";
                }
                else
                {
                    skillSpaceLabel.text = "Space\n넉백";
                }
            }
        }

        if (skillELabel != null)
        {
            float eRem = playerSkills.GetRemainingCooldown(2);
            int eSec = 0;
            if (eRem > 0.05f)
            {
                eSec = Mathf.CeilToInt(eRem);
            }
            if (lastESec != eSec)
            {
                lastESec = eSec;
                if (eSec > 0)
                {
                    skillELabel.text = $"E\n{eSec}s";
                }
                else
                {
                    skillELabel.text = "E\n스턴";
                }
            }
        }
    }

    //오토 전투 버튼 상태 UI 갱신
    void UpdateAutoToggleUI()
    {
        if (autoToggleBox == null || autoToggleLabel == null)
        {
            return;
        }

        if (playerController == null)
        {
            playerController = Object.FindAnyObjectByType<PlayerController>();
        }

        bool active = playerController != null && playerController.isAutoMode;
        if (lastAutoState == active && ((active && autoToggleBox.ClassListContains("auto-active")) || (!active && !autoToggleBox.ClassListContains("auto-active"))))
        {
            return;
        }

        lastAutoState = active;
        if (active == true)
        {
            autoToggleBox.AddToClassList("auto-active");
            autoToggleLabel.text = "AUTO\nON";
        }
        else
        {
            autoToggleBox.RemoveFromClassList("auto-active");
            autoToggleLabel.text = "AUTO\nOFF";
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
                if (lastWaveSec != sec)
                {
                    lastWaveSec = sec;
                    waveWaitLabel.text = $"다음 웨이브까지 {sec}초";
                }
            }
        }
        else
        {
            waveWaitBar.AddToClassList("hidden");
        }
    }
}
