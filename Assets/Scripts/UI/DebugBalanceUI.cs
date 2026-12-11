using UnityEngine;
using UnityEngine.UIElements;

//인게임 디버그 밸런스 수정 및 JSON 저장/불러오기 UI 담당
public class DebugBalanceUI
{
    VisualElement root;
    VisualElement debugPanel;
    Label statusLabel;
    TextField rookCostField, rookDmgField, rookRangeField, rookIntervalField;
    TextField bishopCostField, bishopDmgField, bishopRangeField, bishopIntervalField;
    TextField knightCostField, knightDmgField, knightRangeField, knightIntervalField;
    TextField pawnHpField, pawnSpeedField, pawnGoldField;
    TextField bossHpField, bossSpeedField, bossGoldField;
    TextField kingSpeedField, kingDmgField, kingCdField;
    TextField waveSpawnField, waveDelayField;
    Button applyButton, saveJsonButton, loadJsonButton, closeButton;

    public void Init(VisualElement rootElement)
    {
        root = rootElement;
        debugPanel = root.Q<VisualElement>("DebugBalancePanel");
        statusLabel = root.Q<Label>("DebugStatusLabel");

        rookCostField = root.Q<TextField>("DbgRookCost");
        rookDmgField = root.Q<TextField>("DbgRookDmg");
        rookRangeField = root.Q<TextField>("DbgRookRange");
        rookIntervalField = root.Q<TextField>("DbgRookInterval");

        bishopCostField = root.Q<TextField>("DbgBishopCost");
        bishopDmgField = root.Q<TextField>("DbgBishopDmg");
        bishopRangeField = root.Q<TextField>("DbgBishopRange");
        bishopIntervalField = root.Q<TextField>("DbgBishopInterval");

        knightCostField = root.Q<TextField>("DbgKnightCost");
        knightDmgField = root.Q<TextField>("DbgKnightDmg");
        knightRangeField = root.Q<TextField>("DbgKnightRange");
        knightIntervalField = root.Q<TextField>("DbgKnightInterval");

        pawnHpField = root.Q<TextField>("DbgPawnHp");
        pawnSpeedField = root.Q<TextField>("DbgPawnSpeed");
        pawnGoldField = root.Q<TextField>("DbgPawnGold");

        bossHpField = root.Q<TextField>("DbgBossHp");
        bossSpeedField = root.Q<TextField>("DbgBossSpeed");
        bossGoldField = root.Q<TextField>("DbgBossGold");

        kingSpeedField = root.Q<TextField>("DbgKingSpeed");
        kingDmgField = root.Q<TextField>("DbgKingDmg");
        kingCdField = root.Q<TextField>("DbgKingCd");

        waveSpawnField = root.Q<TextField>("DbgWaveSpawn");
        waveDelayField = root.Q<TextField>("DbgWaveDelay");

        applyButton = root.Q<Button>("DebugApplyButton");
        saveJsonButton = root.Q<Button>("DebugSaveJsonButton");
        loadJsonButton = root.Q<Button>("DebugLoadJsonButton");
        closeButton = root.Q<Button>("DebugCloseButton");

        if (applyButton != null) applyButton.RegisterCallback<ClickEvent>(OnApplyClicked);
        if (saveJsonButton != null) saveJsonButton.RegisterCallback<ClickEvent>(OnSaveJsonClicked);
        if (loadJsonButton != null) loadJsonButton.RegisterCallback<ClickEvent>(OnLoadJsonClicked);
        if (closeButton != null) closeButton.RegisterCallback<ClickEvent>(OnCloseClicked);

        RefreshFieldsFromConfig();
    }

    public bool IsOpen()
    {
        return debugPanel != null && debugPanel.ClassListContains("hidden") == false;
    }

    public void TogglePanel()
    {
        if (debugPanel == null) return;

        if (IsOpen() == true)
        {
            ClosePanel();
        }
        else
        {
            RefreshFieldsFromConfig();
            if (statusLabel != null)
            {
                statusLabel.text = $"JSON 경로: {BalanceJsonManager.GetJsonPath()}";
            }
            debugPanel.RemoveFromClassList("hidden");
        }
    }

    public void ClosePanel()
    {
        if (debugPanel != null)
        {
            debugPanel.AddToClassList("hidden");
        }
    }

    void RefreshFieldsFromConfig()
    {
        BalanceConfigData cfg = BalanceJsonManager.GetConfig();

        SetField(rookCostField, cfg.Rook.cost.ToString());
        SetField(rookDmgField, cfg.Rook.damage.ToString());
        SetField(rookRangeField, cfg.Rook.range.ToString("0.##"));
        SetField(rookIntervalField, cfg.Rook.interval.ToString("0.##"));

        SetField(bishopCostField, cfg.Bishop.cost.ToString());
        SetField(bishopDmgField, cfg.Bishop.damage.ToString());
        SetField(bishopRangeField, cfg.Bishop.range.ToString("0.##"));
        SetField(bishopIntervalField, cfg.Bishop.interval.ToString("0.##"));

        SetField(knightCostField, cfg.Knight.cost.ToString());
        SetField(knightDmgField, cfg.Knight.damage.ToString());
        SetField(knightRangeField, cfg.Knight.range.ToString("0.##"));
        SetField(knightIntervalField, cfg.Knight.interval.ToString("0.##"));

        SetField(pawnHpField, cfg.Pawn.maxHealth.ToString());
        SetField(pawnSpeedField, cfg.Pawn.moveSpeed.ToString("0.###"));
        SetField(pawnGoldField, cfg.Pawn.rewardGold.ToString());

        SetField(bossHpField, cfg.Boss.maxHealth.ToString());
        SetField(bossSpeedField, cfg.Boss.moveSpeed.ToString("0.###"));
        SetField(bossGoldField, cfg.Boss.rewardGold.ToString());

        SetField(kingSpeedField, cfg.King.moveSpeed.ToString("0.##"));
        SetField(kingDmgField, cfg.King.attackDamage.ToString());
        SetField(kingCdField, cfg.King.skillCooldown.ToString("0.##"));

        SetField(waveSpawnField, cfg.Wave.spawnInterval.ToString("0.##"));
        SetField(waveDelayField, cfg.Wave.waveDelay.ToString("0.##"));
    }

    void ApplyFieldsToConfig()
    {
        BalanceConfigData cfg = BalanceJsonManager.GetConfig();

        cfg.Rook.cost = ParseInt(rookCostField, cfg.Rook.cost, 1);
        cfg.Rook.damage = ParseInt(rookDmgField, cfg.Rook.damage, 1);
        cfg.Rook.range = ParseFloat(rookRangeField, cfg.Rook.range, 0.5f);
        cfg.Rook.interval = ParseFloat(rookIntervalField, cfg.Rook.interval, 0.05f);

        cfg.Bishop.cost = ParseInt(bishopCostField, cfg.Bishop.cost, 1);
        cfg.Bishop.damage = ParseInt(bishopDmgField, cfg.Bishop.damage, 1);
        cfg.Bishop.range = ParseFloat(bishopRangeField, cfg.Bishop.range, 0.5f);
        cfg.Bishop.interval = ParseFloat(bishopIntervalField, cfg.Bishop.interval, 0.05f);

        cfg.Knight.cost = ParseInt(knightCostField, cfg.Knight.cost, 1);
        cfg.Knight.damage = ParseInt(knightDmgField, cfg.Knight.damage, 1);
        cfg.Knight.range = ParseFloat(knightRangeField, cfg.Knight.range, 0.5f);
        cfg.Knight.interval = ParseFloat(knightIntervalField, cfg.Knight.interval, 0.05f);

        cfg.Pawn.maxHealth = ParseInt(pawnHpField, cfg.Pawn.maxHealth, 1);
        cfg.Pawn.moveSpeed = ParseFloat(pawnSpeedField, cfg.Pawn.moveSpeed, 0.05f);
        cfg.Pawn.rewardGold = ParseInt(pawnGoldField, cfg.Pawn.rewardGold, 0);

        cfg.Boss.maxHealth = ParseInt(bossHpField, cfg.Boss.maxHealth, 1);
        cfg.Boss.moveSpeed = ParseFloat(bossSpeedField, cfg.Boss.moveSpeed, 0.05f);
        cfg.Boss.rewardGold = ParseInt(bossGoldField, cfg.Boss.rewardGold, 0);

        cfg.King.moveSpeed = ParseFloat(kingSpeedField, cfg.King.moveSpeed, 0.5f);
        cfg.King.attackDamage = ParseInt(kingDmgField, cfg.King.attackDamage, 1);
        cfg.King.skillCooldown = ParseFloat(kingCdField, cfg.King.skillCooldown, 0.5f);

        cfg.Wave.spawnInterval = ParseFloat(waveSpawnField, cfg.Wave.spawnInterval, 0.1f);
        cfg.Wave.waveDelay = ParseFloat(waveDelayField, cfg.Wave.waveDelay, 0.5f);

        BalanceJsonManager.ApplyToSceneObjects();
    }

    void OnApplyClicked(ClickEvent evt)
    {
        ApplyFieldsToConfig();
        if (statusLabel != null) statusLabel.text = "현재 씬 밸런스에 즉시 적용되었습니다.";
    }

    void OnSaveJsonClicked(ClickEvent evt)
    {
        ApplyFieldsToConfig();
        BalanceJsonManager.SaveJson();
        if (statusLabel != null) statusLabel.text = $"JSON 저장 완료: {BalanceJsonManager.GetJsonPath()}";
    }

    void OnLoadJsonClicked(ClickEvent evt)
    {
        bool loaded = BalanceJsonManager.LoadJson(true);
        RefreshFieldsFromConfig();
        if (statusLabel != null)
        {
            statusLabel.text = loaded ? "JSON 파일에서 밸런스를 불러와 적용했습니다." : "저장된 JSON 파일이 없어 기본값을 표시합니다.";
        }
    }

    void OnCloseClicked(ClickEvent evt)
    {
        ClosePanel();
    }

    void SetField(TextField field, string value)
    {
        if (field != null) field.value = value;
    }

    int ParseInt(TextField field, int fallback, int minVal)
    {
        if (field != null && int.TryParse(field.value, out int val) == true)
        {
            return Mathf.Max(minVal, val);
        }
        return fallback;
    }

    float ParseFloat(TextField field, float fallback, float minVal)
    {
        if (field != null && float.TryParse(field.value, out float val) == true)
        {
            return Mathf.Max(minVal, val);
        }
        return fallback;
    }
}
