using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

//체스 증강 선택 및 타워 해금 현황 패널 UI 담당
public class AugmentAndLabUI
{
    VisualElement root;
    TowerBuilder towerBuilder;
    TowerMenuUI towerMenuUI;
    VisualElement augmentPanel;
    VisualElement towerLabPanel;
    Label labPointsLabel;
    Button closeLabButton;
    bool hasShownAugment;
    List<string> towerNames = new List<string> { "룩 타워", "비숍 타워", "나이트 타워", "퀸 타워" };

    //UI 요소 연결 및 콜백 등록
    public void Init(VisualElement rootElement, TowerBuilder builder, TowerMenuUI menuUI)
    {
        root = rootElement;
        towerBuilder = builder;
        towerMenuUI = menuUI;

        augmentPanel = root.Q<VisualElement>("AugmentPanel");
        towerLabPanel = root.Q<VisualElement>("TowerLabPanel");
        labPointsLabel = root.Q<Label>("LabPointsLabel");
        closeLabButton = root.Q<Button>("CloseLabButton");

        for (int i = 0; i < 3; i++)
        {
            Button cardBtn = root.Q<Button>($"AugmentCard{i}");
            if (cardBtn != null)
            {
                cardBtn.userData = i;
                cardBtn.RegisterCallback<ClickEvent>(OnAugmentCardClicked);
            }
        }

        if (closeLabButton != null)
        {
            closeLabButton.RegisterCallback<ClickEvent>(OnCloseLabClicked);
        }
        if (towerLabPanel != null)
        {
            towerLabPanel.RegisterCallback<ClickEvent>(OnLabBackgroundClicked);
        }
    }

    //포탈 진입 시 체스 증강 카드 표시 확인
    public void CheckStageClear()
    {
        if (MainManager.instance == null || augmentPanel == null)
        {
            return;
        }

        if (MainManager.instance.isWaitingAugment == false)
        {
            hasShownAugment = false;
            return;
        }

        if (MainManager.instance.isWaitingAugment == true && hasShownAugment == false)
        {
            hasShownAugment = true;
            ShowAugmentCards();
        }
    }

    //체스 증강 3종 배치
    void ShowAugmentCards()
    {
        if (towerMenuUI != null)
        {
            towerMenuUI.CloseAllMenus();
        }

        for (int i = 0; i < 3; i++)
        {
            Button cardBtn = root.Q<Button>($"AugmentCard{i}");
            if (cardBtn != null)
            {
                cardBtn.userData = i;
                cardBtn.text = GetAugmentText(i);
            }
        }

        if (towerBuilder != null)
        {
            towerBuilder.isMenuOpen = true;
        }
        augmentPanel.RemoveFromClassList("hidden");
    }

    //체스 증강 카드 텍스트 반환
    string GetAugmentText(int augmentId)
    {
        if (augmentId == 0)
        {
            return "[캐슬링]\n\n타워 공격력 +3\n타워 사거리 +1.0\n스킬 쿨타임 -1초";
        }
        if (augmentId == 1)
        {
            return "[앙파상]\n\n킹 이동속도 +2.0\n킹 공격력 +5\n공격 속도 증가";
        }
        return "[퀸스 갬빗]\n\n타워 비용 -3G\n처치당 골드 +3G";
    }

    //증강 카드 선택 클릭 후 다음 스테이지 이동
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

        if (MainManager.instance != null)
        {
            MainManager.instance.isWaitingAugment = false;
            MainManager.instance.isGamePaused = false;
            string nextScene = MainManager.instance.pendingNextSceneName;
            MainManager.instance.PrepareNextStage();

            if (nextScene == null || nextScene == "")
            {
                nextScene = SceneManager.GetActiveScene().name;
            }
            SceneManager.LoadScene(nextScene);
        }
    }

    //타워 해금 현황 창 열기
    public void OpenLab()
    {
        if (towerLabPanel == null)
        {
            return;
        }

        RefreshTowerLab();
        towerLabPanel.RemoveFromClassList("hidden");
    }

    //타워 해금 현황 창 닫기
    void OnCloseLabClicked(ClickEvent evt)
    {
        if (towerLabPanel != null)
        {
            towerLabPanel.AddToClassList("hidden");
        }
    }

    //타워 해금 현황 바깥 배경 클릭 시 닫기
    void OnLabBackgroundClicked(ClickEvent evt)
    {
        if (evt.target == evt.currentTarget && towerLabPanel != null)
        {
            towerLabPanel.AddToClassList("hidden");
        }
    }

    //타워 해금 현황 UI 갱신
    void RefreshTowerLab()
    {
        if (MainManager.instance == null || root == null)
        {
            return;
        }

        if (labPointsLabel != null)
        {
            labPointsLabel.text = $"누적 플레이 횟수: {MainManager.instance.totalGamesPlayed}판";
        }

        for (int i = 0; i < 4; i++)
        {
            Button labBtn = root.Q<Button>($"LabBtn{i}");
            if (labBtn != null)
            {
                labBtn.RemoveFromClassList("lab-btn-locked");
                labBtn.RemoveFromClassList("lab-btn-max");

                if (MainManager.instance.IsTowerUnlocked(i) == true)
                {
                    labBtn.AddToClassList("lab-btn-max");
                    labBtn.text = $"{towerNames[i]}\n[해금 완료]";
                }
                else
                {
                    labBtn.AddToClassList("lab-btn-locked");
                    if (i == 2)
                    {
                        labBtn.text = $"{towerNames[i]}\n[조건: 1판 플레이]";
                    }
                    else
                    {
                        labBtn.text = $"{towerNames[i]}\n[시크릿: {MainManager.instance.totalGamesPlayed}/100판]";
                    }
                }
            }
        }
    }
}
