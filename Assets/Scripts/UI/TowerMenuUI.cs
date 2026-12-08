using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

//타워 설치/관리 원형 링 및 설명 툴팁 UI 담당
public class TowerMenuUI
{
    VisualElement root;
    TowerBuilder towerBuilder;
    Camera mainCamera;
    VisualElement towerBuildPanel;
    VisualElement towerManagePanel;
    VisualElement radialBuildAnchor;
    VisualElement radialManageAnchor;
    VisualElement buildTooltipBox;
    Label towerInfoLabel;
    Label buildTooltipTitle;
    Label buildTooltipDesc;
    Label buildTooltipHint;
    Label warningToast;
    Button closeBuildButton;
    Button upgradeTowerButton;
    Button relocateButton;
    Button demolishButton;
    Button closeManageButton;
    Vector3Int currentTargetCell;
    Vector3 currentRadialWorldPos;
    GameObject currentTargetTower;
    int selectedBuildIndex = -1;
    int menuOpenedFrame = -10;
    float warningToastTimer;
    List<string> towerNames = new List<string> { "룩 타워", "비숍 타워", "나이트 타워", "퀸 타워" };
    List<string> shortTowerNames = new List<string> { "룩", "비숍", "나이트", "퀸" };
    List<string> towerDescs = new List<string>
    {
        "직선 강타 타워\n안정적인 단일 화력으로 적을 저격합니다.",
        "원거리 마법 타워\n넓은 사거리와 빠른 공속으로 지원합니다.",
        "기동 돌격 타워\n강력한 한 방으로 적진을 돌파합니다.",
        "최강 만능 타워\n압도적인 화력과 사거리를 자랑합니다."
    };

    //UI 요소 연결 및 콜백 등록
    public void Init(VisualElement rootElement, TowerBuilder builder, Camera cam)
    {
        root = rootElement;
        towerBuilder = builder;
        mainCamera = cam;

        towerBuildPanel = root.Q<VisualElement>("TowerBuildPanel");
        towerManagePanel = root.Q<VisualElement>("TowerManagePanel");
        radialBuildAnchor = root.Q<VisualElement>("RadialBuildAnchor");
        radialManageAnchor = root.Q<VisualElement>("RadialManageAnchor");
        buildTooltipBox = root.Q<VisualElement>("BuildTooltipBox");
        towerInfoLabel = root.Q<Label>("TowerInfoLabel");
        buildTooltipTitle = root.Q<Label>("BuildTooltipTitle");
        buildTooltipDesc = root.Q<Label>("BuildTooltipDesc");
        buildTooltipHint = root.Q<Label>("BuildTooltipHint");
        warningToast = root.Q<Label>("WarningToast");
        closeBuildButton = root.Q<Button>("CloseBuildButton");
        upgradeTowerButton = root.Q<Button>("UpgradeTowerButton");
        relocateButton = root.Q<Button>("RelocateButton");
        demolishButton = root.Q<Button>("DemolishButton");
        closeManageButton = root.Q<Button>("CloseManageButton");

        if (warningToast != null)
        {
            warningToast.pickingMode = PickingMode.Ignore;
        }
        if (radialBuildAnchor != null)
        {
            radialBuildAnchor.pickingMode = PickingMode.Ignore;
        }
        if (radialManageAnchor != null)
        {
            radialManageAnchor.pickingMode = PickingMode.Ignore;
        }

        List<VisualElement> ringCircles = root.Query<VisualElement>(className: "radial-ring-circle").ToList();
        for (int i = 0; i < ringCircles.Count; i++)
        {
            ringCircles[i].pickingMode = PickingMode.Ignore;
        }

        RegisterCallbacks();
    }

    //버튼 및 배경 클릭 이벤트 등록
    void RegisterCallbacks()
    {
        for (int i = 0; i < 4; i++)
        {
            Button towerBtn = root.Q<Button>($"TowerBtn{i}");
            if (towerBtn != null)
            {
                towerBtn.userData = i;
                towerBtn.RegisterCallback<PointerEnterEvent>(OnTowerBuildButtonHoverEnter);
                towerBtn.RegisterCallback<PointerLeaveEvent>(OnTowerBuildButtonHoverLeave);
                towerBtn.RegisterCallback<ClickEvent>(OnTowerBuildButtonClicked);
            }
        }

        if (closeBuildButton != null)
        {
            closeBuildButton.RegisterCallback<ClickEvent>(OnCloseMenuClicked);
        }
        if (upgradeTowerButton != null)
        {
            upgradeTowerButton.RegisterCallback<ClickEvent>(OnUpgradeTowerClicked);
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
    }

    //매 프레임 원형 메뉴 위치 고정 및 경고 토스트 갱신
    public void Update()
    {
        UpdateWarningToast();
        UpdateRadialAnchorFollow();
    }

    //열린 원형 메뉴가 카메라 이동에 따라가지 않고 타워/슬롯 월드 위치에 고정되도록 갱신
    void UpdateRadialAnchorFollow()
    {
        if (towerBuildPanel != null && towerBuildPanel.ClassListContains("hidden") == false)
        {
            PositionRadialAnchor(radialBuildAnchor, currentRadialWorldPos, true);
        }

        if (towerManagePanel != null && towerManagePanel.ClassListContains("hidden") == false)
        {
            PositionRadialAnchor(radialManageAnchor, currentRadialWorldPos, false);
        }
    }

    //타워 메뉴 열림 여부 확인
    public bool IsTowerMenuOpen()
    {
        bool buildOpen = towerBuildPanel != null && towerBuildPanel.ClassListContains("hidden") == false;
        bool manageOpen = towerManagePanel != null && towerManagePanel.ClassListContains("hidden") == false;
        return buildOpen || manageOpen;
    }

    //타워 설치 메뉴 열기
    public void OpenBuildMenu(Vector3Int cellPos)
    {
        if (towerBuildPanel == null)
        {
            return;
        }

        currentTargetCell = cellPos;
        currentTargetTower = null;
        selectedBuildIndex = -1;
        menuOpenedFrame = Time.frameCount;

        if (towerManagePanel != null)
        {
            towerManagePanel.AddToClassList("hidden");
        }
        if (buildTooltipBox != null)
        {
            buildTooltipBox.AddToClassList("hidden");
        }
        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = true;
            currentRadialWorldPos = towerBuilder.GetCellWorldCenter(cellPos);
            PositionRadialAnchor(radialBuildAnchor, currentRadialWorldPos, true);
        }

        RefreshBuildButtons();
        towerBuildPanel.RemoveFromClassList("hidden");
    }

    //해금 상태에 따라 4종 설치 버튼 갱신
    void RefreshBuildButtons()
    {
        if (MainManager.instance == null || root == null)
        {
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            Button towerBtn = root.Q<Button>($"TowerBtn{i}");
            if (towerBtn != null)
            {
                towerBtn.RemoveFromClassList("radial-btn-selected");
                towerBtn.SetEnabled(true);
                if (MainManager.instance.IsTowerUnlocked(i) == true)
                {
                    towerBtn.RemoveFromClassList("tower-btn-locked");
                    if (selectedBuildIndex == i)
                    {
                        towerBtn.AddToClassList("radial-btn-selected");
                    }
                    towerBtn.text = shortTowerNames[i];
                }
                else
                {
                    towerBtn.AddToClassList("tower-btn-locked");
                    if (i == 2)
                    {
                        towerBtn.text = $"{shortTowerNames[i]}\n(1판)";
                    }
                    else
                    {
                        towerBtn.text = $"{shortTowerNames[i]}\n(100판)";
                    }
                }
            }
        }
    }

    //타워 관리 메뉴 열기
    public void OpenManageMenu(Vector3Int cellPos, GameObject towerObj)
    {
        if (towerManagePanel == null)
        {
            return;
        }

        currentTargetCell = cellPos;
        currentTargetTower = towerObj;
        menuOpenedFrame = Time.frameCount;

        if (towerBuildPanel != null)
        {
            towerBuildPanel.AddToClassList("hidden");
        }
        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = true;
            currentRadialWorldPos = towerBuilder.GetCellWorldCenter(cellPos);
            PositionRadialAnchor(radialManageAnchor, currentRadialWorldPos, false);
            if (relocateButton != null)
            {
                relocateButton.text = $"이동\n{towerBuilder.GetFinalTowerCost()}G";
            }
            if (demolishButton != null)
            {
                demolishButton.text = $"판매\n+{towerBuilder.refundGold}G";
            }
        }

        RefreshManageInfo();
        towerManagePanel.RemoveFromClassList("hidden");
    }

    //선택된 타워 레벨 및 업그레이드 버튼 갱신
    void RefreshManageInfo()
    {
        if (currentTargetTower == null)
        {
            return;
        }

        TowerBase tower = currentTargetTower.GetComponent<TowerBase>();
        if (tower == null)
        {
            return;
        }

        if (towerInfoLabel != null)
        {
            towerInfoLabel.text = $"Lv.{tower.towerLevel}/{tower.maxTowerLevel} | 공격력 {tower.GetFinalDamage()}";
        }

        if (upgradeTowerButton != null)
        {
            if (tower.towerLevel >= tower.maxTowerLevel)
            {
                upgradeTowerButton.SetEnabled(false);
                upgradeTowerButton.text = "최대\nMAX";
            }
            else
            {
                upgradeTowerButton.SetEnabled(true);
                upgradeTowerButton.text = $"강화\n{tower.upgradeGoldCost}G";
            }
        }
    }

    //원형 타워 메뉴를 클릭된 슬롯 위치로 배치
    void PositionRadialAnchor(VisualElement anchor, Vector3 worldPos, bool adjustTooltipSide)
    {
        if (anchor == null || root == null)
        {
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null || root.panel == null)
        {
            return;
        }

        Vector2 panelPos = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, worldPos, mainCamera);
        anchor.style.left = panelPos.x - 110f;
        anchor.style.top = panelPos.y - 110f;

        if (adjustTooltipSide == true && buildTooltipBox != null)
        {
            float panelW = root.worldBound.width;
            if (float.IsNaN(panelW) == true || panelW <= 0f)
            {
                panelW = 1280f;
            }

            if (panelPos.x > panelW - 350f)
            {
                buildTooltipBox.AddToClassList("radial-tooltip-left");
            }
            else
            {
                buildTooltipBox.RemoveFromClassList("radial-tooltip-left");
            }
        }
    }

    //모든 타워 메뉴 닫기
    public void CloseAllMenus()
    {
        if (towerBuildPanel != null)
        {
            towerBuildPanel.AddToClassList("hidden");
        }
        if (towerManagePanel != null)
        {
            towerManagePanel.AddToClassList("hidden");
        }
        if (closeBuildButton != null)
        {
            closeBuildButton.Blur();
        }
        if (closeManageButton != null)
        {
            closeManageButton.Blur();
        }
        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = false;
        }

        selectedBuildIndex = -1;
        currentTargetTower = null;
    }

    //타워 설치 버튼 마우스 호버 시 설명 툴팁 표시
    void OnTowerBuildButtonHoverEnter(PointerEnterEvent evt)
    {
        Button hoveredBtn = evt.currentTarget as Button;
        if (hoveredBtn == null || hoveredBtn.userData == null)
        {
            return;
        }

        int towerIndex = (int)hoveredBtn.userData;
        selectedBuildIndex = towerIndex;
        ShowBuildTooltip(towerIndex);
        RefreshBuildButtons();
    }

    //타워 설치 버튼에서 마우스가 벗어나면 툴팁 숨김
    void OnTowerBuildButtonHoverLeave(PointerLeaveEvent evt)
    {
        Button leftBtn = evt.currentTarget as Button;
        if (leftBtn == null || leftBtn.userData == null)
        {
            return;
        }

        int towerIndex = (int)leftBtn.userData;
        if (selectedBuildIndex == towerIndex)
        {
            selectedBuildIndex = -1;
            if (buildTooltipBox != null)
            {
                buildTooltipBox.AddToClassList("hidden");
            }
            RefreshBuildButtons();
        }
    }

    //타워 설치 버튼 클릭 시 즉시 설치 실행
    void OnTowerBuildButtonClicked(ClickEvent evt)
    {
        if (Time.frameCount <= menuOpenedFrame + 1)
        {
            return;
        }

        Button clickedBtn = evt.currentTarget as Button;
        if (clickedBtn == null || clickedBtn.userData == null)
        {
            return;
        }

        int towerIndex = (int)clickedBtn.userData;
        if (MainManager.instance != null && MainManager.instance.IsTowerUnlocked(towerIndex) == false)
        {
            ShowBuildTooltip(towerIndex);
            return;
        }

        if (towerBuilder != null)
        {
            if (towerBuilder.InstallTowerAtCell(currentTargetCell, towerIndex) == true)
            {
                CloseAllMenus();
                return;
            }

            ShowGoldWarning(towerBuilder.GetFinalTowerCost(towerIndex));
        }
    }

    //선택한 타워 설명 툴팁 표시
    void ShowBuildTooltip(int towerIndex)
    {
        if (buildTooltipBox == null || towerIndex < 0 || towerIndex >= towerNames.Count)
        {
            return;
        }

        int cost = 10;
        if (towerBuilder != null)
        {
            cost = towerBuilder.GetFinalTowerCost(towerIndex);
        }

        bool unlocked = true;
        if (MainManager.instance != null)
        {
            unlocked = MainManager.instance.IsTowerUnlocked(towerIndex);
        }

        if (buildTooltipTitle != null)
        {
            if (unlocked == true)
            {
                buildTooltipTitle.text = $"{towerNames[towerIndex]} ({cost}G)";
            }
            else
            {
                buildTooltipTitle.text = $"{towerNames[towerIndex]} (잠금)";
            }
        }
        if (buildTooltipDesc != null && towerIndex < towerDescs.Count)
        {
            buildTooltipDesc.text = towerDescs[towerIndex];
        }

        if (buildTooltipHint != null && MainManager.instance != null)
        {
            if (unlocked == false)
            {
                buildTooltipHint.AddToClassList("tooltip-hint-error");
                if (towerIndex == 2)
                {
                    buildTooltipHint.text = "1판 플레이 후 해금됩니다.";
                }
                else
                {
                    buildTooltipHint.text = "100판 이상 진행 시 해금됩니다.";
                }
            }
            else if (MainManager.instance.currentGold >= cost)
            {
                buildTooltipHint.RemoveFromClassList("tooltip-hint-error");
                buildTooltipHint.text = "클릭하여 즉시 설치";
            }
            else
            {
                buildTooltipHint.AddToClassList("tooltip-hint-error");
                buildTooltipHint.text = $"골드가 부족합니다! (필요: {cost}G)";
            }
        }

        buildTooltipBox.RemoveFromClassList("hidden");
    }

    //골드 부족 경고 표시
    void ShowGoldWarning(int requiredCost)
    {
        if (buildTooltipHint != null)
        {
            buildTooltipHint.AddToClassList("tooltip-hint-error");
            buildTooltipHint.text = $"골드가 부족합니다! (필요: {requiredCost}G)";
        }

        if (warningToast != null)
        {
            warningToast.text = $"골드가 부족합니다! (필요: {requiredCost}G)";
            warningToast.RemoveFromClassList("hidden");
            warningToastTimer = 1.5f;
        }
    }

    //경고 토스트 타이머 갱신
    void UpdateWarningToast()
    {
        if (warningToastTimer > 0f)
        {
            warningToastTimer -= Time.deltaTime;
            if (warningToastTimer <= 0f && warningToast != null)
            {
                warningToast.AddToClassList("hidden");
            }
        }
    }

    //인게임 타워 업그레이드 버튼 클릭
    void OnUpgradeTowerClicked(ClickEvent evt)
    {
        if (Time.frameCount <= menuOpenedFrame + 1)
        {
            return;
        }

        if (currentTargetTower != null)
        {
            TowerBase tower = currentTargetTower.GetComponent<TowerBase>();
            if (tower != null)
            {
                if (tower.UpgradeInGame() == true)
                {
                    RefreshManageInfo();
                }
                else
                {
                    ShowGoldWarning(tower.upgradeGoldCost);
                }
            }
        }
    }

    //타워 재배치 버튼 클릭
    void OnRelocateButtonClicked(ClickEvent evt)
    {
        if (Time.frameCount <= menuOpenedFrame + 1)
        {
            return;
        }

        if (towerBuilder != null)
        {
            towerBuilder.StartRelocate(currentTargetCell);
        }

        CloseAllMenus();
    }

    //타워 판매 버튼 클릭
    void OnDemolishButtonClicked(ClickEvent evt)
    {
        if (Time.frameCount <= menuOpenedFrame + 1)
        {
            return;
        }

        if (towerBuilder != null)
        {
            towerBuilder.DemolishTower(currentTargetCell);
        }

        CloseAllMenus();
    }

    //메뉴 닫기 버튼 클릭
    void OnCloseMenuClicked(ClickEvent evt)
    {
        if (Time.frameCount <= menuOpenedFrame + 1)
        {
            return;
        }

        evt.StopPropagation();
        CloseAllMenus();
    }

    //타워 메뉴 바깥 배경 클릭 시 닫기
    void OnOverlayBackgroundClicked(ClickEvent evt)
    {
        if (Time.frameCount <= menuOpenedFrame + 1)
        {
            return;
        }

        if (evt.target == evt.currentTarget)
        {
            CloseAllMenus();
        }
    }
}
