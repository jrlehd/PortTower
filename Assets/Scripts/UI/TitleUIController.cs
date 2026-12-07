using UnityEngine;
using UnityEngine.UIElements;

//타이틀 시작 화면 UI 컨트롤러
public class TitleUIController : MonoBehaviour
{
    PanelRenderer panelRenderer;
    VisualElement root;
    Button newGameButton;
    Button continueButton;
    Button quitButton;

    void Start()
    {
        panelRenderer = GetComponent<PanelRenderer>();
        if (panelRenderer != null)
        {
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }
    }

    //UI 로드 콜백
    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        this.root = root;
        newGameButton = root.Q<Button>("NewGameButton");
        continueButton = root.Q<Button>("ContinueButton");
        quitButton = root.Q<Button>("QuitButton");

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

        RefreshContinueButton();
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
        // Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#endif
    }
}
