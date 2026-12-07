using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

//스테이지 선택 지도 화면 UI 컨트롤러
public class MapSelectUIController : MonoBehaviour
{
    PanelRenderer panelRenderer;
    Button stage1Button;
    Button stage2Button;
    Button backToTitleButton;
    Label stage2Label;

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
        stage1Button = root.Q<Button>("Stage1Button");
        stage2Button = root.Q<Button>("Stage2Button");
        backToTitleButton = root.Q<Button>("BackToTitleButton");
        stage2Label = root.Q<Label>("Stage2Label");

        if (stage1Button != null)
        {
            stage1Button.RegisterCallback<ClickEvent>(OnStage1Clicked);
        }
        if (stage2Button != null)
        {
            stage2Button.RegisterCallback<ClickEvent>(OnStage2Clicked);
        }
        if (backToTitleButton != null)
        {
            backToTitleButton.RegisterCallback<ClickEvent>(OnBackToTitleClicked);
        }

        RefreshStageUnlock();
    }

    //사막 스테이지 해금 여부 반영
    void RefreshStageUnlock()
    {
        if (stage2Button == null)
        {
            return;
        }

        int savedStage = SaveManager.LoadSave();
        bool isDesertUnlocked = savedStage >= 2;
        stage2Button.SetEnabled(isDesertUnlocked);

        if (isDesertUnlocked == true)
        {
            stage2Button.RemoveFromClassList("stage-flag-locked");
            if (stage2Label != null)
            {
                stage2Label.text = "2. 사막 유적";
            }
        }
        else
        {
            stage2Button.AddToClassList("stage-flag-locked");
            if (stage2Label != null)
            {
                stage2Label.text = "2. 사막 유적 (잠금)";
            }
        }
    }

    //1스테이지 초원 시작
    void OnStage1Clicked(ClickEvent evt)
    {
        if (MainManager.instance != null)
        {
            MainManager.instance.currentStage = 1;
            MainManager.instance.StartGame();
        }
        SceneManager.LoadScene("Stage1_Grass");
    }

    //2스테이지 사막 시작
    void OnStage2Clicked(ClickEvent evt)
    {
        if (SaveManager.LoadSave() < 2)
        {
            return;
        }
        if (MainManager.instance != null)
        {
            MainManager.instance.currentStage = 2;
            MainManager.instance.StartGame();
        }
        SceneManager.LoadScene("Stage2_Desert");
    }

    //타이틀 화면으로 복귀
    void OnBackToTitleClicked(ClickEvent evt)
    {
        SceneManager.LoadScene("TitleScene");
    }
}
