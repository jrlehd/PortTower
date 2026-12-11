using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

//타이틀 시작 화면 UI 컨트롤러
public class TitleUIController : MonoBehaviour
{
    PanelRenderer panelRenderer;
    VisualElement root;
    Button newGameButton;
    Button continueButton;
    Button quitButton;
    Button debugButton;
    DebugBalanceUI debugBalanceUI = new DebugBalanceUI();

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
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame == true)
        {
            debugBalanceUI.TogglePanel();
        }
    }

    //UI 로드 콜백
    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        this.root = root;
        newGameButton = root.Q<Button>("NewGameButton");
        continueButton = root.Q<Button>("ContinueButton");
        quitButton = root.Q<Button>("QuitButton");
        debugButton = root.Q<Button>("DebugButton");

        if (newGameButton != null)
        {
            newGameButton.RegisterCallback<ClickEvent>(OnNewGameClicked);
        }

        if (continueButton != null)
        {
            continueButton.RegisterCallback<ClickEvent>(OnContinueClicked);
        }

        if (quitButton != null)
        {
            quitButton.RegisterCallback<ClickEvent>(OnQuitClicked);
        }

        if (debugButton != null)
        {
            debugButton.RegisterCallback<ClickEvent>(OnDebugClicked);
        }

        debugBalanceUI.Init(root);
        RefreshContinueButton();
        RefreshTowerUnlockList();
    }

    //타이틀 오른쪽 타워 해금 현황 갱신
    void RefreshTowerUnlockList()
    {
        if (root == null)
        {
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            VisualElement row = root.Q<VisualElement>($"TitleTowerRow{i}");
            Label statusLabel = root.Q<Label>($"TitleTowerStatus{i}");
            bool isUnlocked = i < 2;

            if (MainManager.instance != null && i < MainManager.instance.unlockedTowers.Count)
            {
                isUnlocked = MainManager.instance.unlockedTowers[i];
            }

            if (row != null)
            {
                row.EnableInClassList("title-unlock-row-locked", !isUnlocked);
            }

            if (statusLabel != null)
            {
                statusLabel.EnableInClassList("title-unlock-status-locked", !isUnlocked);
                if (isUnlocked == true)
                {
                    statusLabel.text = "해금됨";
                }
                else if (i == 2)
                {
                    statusLabel.text = "잠김 (1판 플레이)";
                }
                else
                {
                    statusLabel.text = "잠김";
                }
            }
        }
    }

    //이어하기 버튼 활성화 여부 갱신
    void RefreshContinueButton()
    {
        if (continueButton == null)
        {
            return;
        }

        bool canContinue = false;
        if (MainManager.instance != null && MainManager.instance.hasSavedRun == true)
        {
            canContinue = true;
        }

        if (canContinue == true)
        {
            continueButton.SetEnabled(true);
            continueButton.RemoveFromClassList("title-menu-btn-disabled");
        }
        else
        {
            continueButton.SetEnabled(false);
            continueButton.AddToClassList("title-menu-btn-disabled");
        }
    }

    //Debug 클릭
    void OnDebugClicked(ClickEvent evt)
    {
        debugBalanceUI.TogglePanel();
    }

    //New Game 클릭
    void OnNewGameClicked(ClickEvent evt)
    {
        if (MainManager.instance != null)
        {
            MainManager.instance.StartNewGame();
        }
    }

    //Continue 클릭
    void OnContinueClicked(ClickEvent evt)
    {
        if (MainManager.instance != null)
        {
            MainManager.instance.ContinueGame();
        }
    }

    //Quit 클릭
    void OnQuitClicked(ClickEvent evt)
    {
        Debug.Log("게임 종료가 호출되었습니다.");
        // Application.Quit(); //빌드 이후 끌때 사용
        UnityEditor.EditorApplication.ExitPlaymode(); //유니티 플레이모드에서 사용
    }
}
