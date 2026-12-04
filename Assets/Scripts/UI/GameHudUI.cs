using UnityEngine;
using UnityEngine.UIElements;

//인게임 상단/하단 HUD, 미니맵, 스킬 쿨타임 및 포탈 안내 UI 담당
public class GameHudUI
{
    VisualElement root;
    WaveManager waveManager;
    Camera mainCamera;
    CameraController cameraController;
    PlayerSkills playerSkills;
    RenderTexture minimapTexture;
    VisualElement waveWaitBar;
    VisualElement portalGuideBar;
    VisualElement minimapDisplay;
    Label waveLabel;
    Label goldLabel;
    Label healthLabel;
    Label waveWaitLabel;
    Label skillQLabel;
    Label skillSpaceLabel;
    Label skillELabel;

    //UI 요소 연결 및 미니맵 초기화
    public void Init(VisualElement rootElement, WaveManager waveMgr, Camera cam, CameraController camCtrl, PlayerSkills skills, RenderTexture minimapRT)
    {
        root = rootElement;
        waveManager = waveMgr;
        mainCamera = cam;
        cameraController = camCtrl;
        playerSkills = skills;
        minimapTexture = minimapRT;

        waveWaitBar = root.Q<VisualElement>("WaveWaitBar");
        portalGuideBar = root.Q<VisualElement>("PortalGuideBar");
        minimapDisplay = root.Q<VisualElement>("MinimapDisplay");
        waveLabel = root.Q<Label>("WaveLabel");
        goldLabel = root.Q<Label>("GoldLabel");
        healthLabel = root.Q<Label>("HealthLabel");
        waveWaitLabel = root.Q<Label>("WaveWaitLabel");
        skillQLabel = root.Q<Label>("SkillQLabel");
        skillSpaceLabel = root.Q<Label>("SkillSpaceLabel");
        skillELabel = root.Q<Label>("SkillELabel");

        Label portalGuideLabel = root.Q<Label>("PortalGuideLabel");
        if (portalGuideBar != null)
        {
            portalGuideBar.pickingMode = PickingMode.Ignore;
        }
        if (portalGuideLabel != null)
        {
            portalGuideLabel.pickingMode = PickingMode.Ignore;
        }

        SetupMinimap();
    }

    //매 프레임 HUD 정보 갱신
    public void Update()
    {
        if (MainManager.instance == null || root == null)
        {
            return;
        }

        if (waveLabel != null && waveManager != null)
        {
            waveLabel.text = $"웨이브 {MainManager.instance.currentWave} / {waveManager.maxWavesPerStage}";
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
            playerSkills = Object.FindFirstObjectByType<PlayerSkills>();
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

            SpriteRenderer[] renderers = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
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
}
