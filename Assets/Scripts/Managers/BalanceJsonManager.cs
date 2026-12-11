using System;
using System.IO;
using UnityEngine;

[Serializable]
public class TowerBalanceEntry
{
    public int cost = 10;
    public int damage = 10;
    public float range = 5f;
    public float interval = 1f;
}

[Serializable]
public class EnemyBalanceEntry
{
    public int maxHealth = 96;
    public float moveSpeed = 0.55f;
    public int rewardGold = 10;
}

[Serializable]
public class PlayerBalanceEntry
{
    public float moveSpeed = 3.2f;
    public int attackDamage = 5;
    public float skillCooldown = 4f;
}

[Serializable]
public class WaveBalanceEntry
{
    public float spawnInterval = 1.5f;
    public float waveDelay = 3f;
}

[Serializable]
public class BalanceConfigData
{
    public TowerBalanceEntry Rook = new TowerBalanceEntry { cost = 10, damage = 12, range = 5f, interval = 2f };
    public TowerBalanceEntry Bishop = new TowerBalanceEntry { cost = 10, damage = 20, range = 4.2f, interval = 2f };
    public TowerBalanceEntry Knight = new TowerBalanceEntry { cost = 10, damage = 1, range = 5f, interval = 0.15f };
    public EnemyBalanceEntry Pawn = new EnemyBalanceEntry { maxHealth = 96, moveSpeed = 0.55f, rewardGold = 10 };
    public EnemyBalanceEntry Boss = new EnemyBalanceEntry { maxHealth = 780, moveSpeed = 0.425f, rewardGold = 10 };
    public PlayerBalanceEntry King = new PlayerBalanceEntry { moveSpeed = 3.2f, attackDamage = 5, skillCooldown = 4f };
    public WaveBalanceEntry Wave = new WaveBalanceEntry { spawnInterval = 1.5f, waveDelay = 3f };
}

//팀원 밸런스 조율 및 데이터 공유용 JSON 저장/불러오기 매니저
public static class BalanceJsonManager
{
    static BalanceConfigData cachedConfig;

    public static string GetJsonPath()
    {
        return Path.Combine(Application.persistentDataPath, "balance_config.json");
    }

    public static BalanceConfigData GetConfig()
    {
        if (cachedConfig == null)
        {
            if (File.Exists(GetJsonPath()) == true)
            {
                LoadJson(false);
            }
            else
            {
                cachedConfig = new BalanceConfigData();
            }
        }
        return cachedConfig;
    }

    public static void SaveJson()
    {
        BalanceConfigData config = GetConfig();
        string path = GetJsonPath();
        string json = JsonUtility.ToJson(config, true);
        File.WriteAllText(path, json);
        Debug.Log($"밸런스 JSON 저장 완료: {path}");
    }

    public static bool LoadJson(bool applyToScene = true)
    {
        string path = GetJsonPath();
        if (File.Exists(path) == false)
        {
            cachedConfig = new BalanceConfigData();
            return false;
        }

        string json = File.ReadAllText(path);
        cachedConfig = JsonUtility.FromJson<BalanceConfigData>(json);
        if (cachedConfig == null)
        {
            cachedConfig = new BalanceConfigData();
            return false;
        }

        if (applyToScene == true)
        {
            ApplyToSceneObjects();
        }
        return true;
    }

    public static int GetTowerCost(int towerIndex, int fallbackCost)
    {
        BalanceConfigData config = GetConfig();
        if (towerIndex == 0) return config.Rook.cost;
        if (towerIndex == 1) return config.Bishop.cost;
        if (towerIndex == 2) return config.Knight.cost;
        return fallbackCost;
    }

    public static void ApplyToTower(TowerBase tower)
    {
        if (tower == null) return;

        BalanceConfigData config = GetConfig();
        TowerBalanceEntry entry = null;
        if (tower is RookTower) entry = config.Rook;
        else if (tower is BishopTower) entry = config.Bishop;
        else if (tower is KnightTower) entry = config.Knight;

        if (entry != null)
        {
            tower.attackDamage = entry.damage + Mathf.Max(0, tower.towerLevel - 1) * 2;
            tower.attackRange = entry.range + Mathf.Max(0, tower.towerLevel - 1) * 0.5f;
            tower.attackInterval = entry.interval;
        }
    }

    public static void ApplyToEnemy(EnemyController enemy)
    {
        if (enemy == null) return;

        BalanceConfigData config = GetConfig();
        bool isBoss = enemy.gameObject.name.Contains("Boss");
        EnemyBalanceEntry entry = isBoss ? config.Boss : config.Pawn;

        enemy.maxHealth = entry.maxHealth;
        enemy.moveSpeed = entry.moveSpeed;
        enemy.rewardGold = entry.rewardGold;
    }

    public static void ApplyToPlayer(PlayerController player)
    {
        if (player == null) return;

        BalanceConfigData config = GetConfig();
        player.moveSpeed = config.King.moveSpeed;
        player.attackDamage = config.King.attackDamage;
    }

    public static void ApplyToSkills(PlayerSkills skills)
    {
        if (skills == null) return;

        BalanceConfigData config = GetConfig();
        skills.skillCooldown = config.King.skillCooldown;
    }

    public static void ApplyToWave(WaveManager wave)
    {
        if (wave == null) return;

        BalanceConfigData config = GetConfig();
        wave.spawnInterval = config.Wave.spawnInterval;
        wave.waveDelay = config.Wave.waveDelay;
    }

    public static void ApplyToSceneObjects()
    {
        TowerBase[] towers = UnityEngine.Object.FindObjectsByType<TowerBase>();
        for (int i = 0; i < towers.Length; i++)
        {
            ApplyToTower(towers[i]);
        }

        EnemyController[] enemies = UnityEngine.Object.FindObjectsByType<EnemyController>();
        for (int i = 0; i < enemies.Length; i++)
        {
            ApplyToEnemy(enemies[i]);
            if (enemies[i].currentHealth > enemies[i].maxHealth)
            {
                enemies[i].currentHealth = enemies[i].maxHealth;
            }
        }

        PlayerController player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
        ApplyToPlayer(player);

        PlayerSkills skills = UnityEngine.Object.FindAnyObjectByType<PlayerSkills>();
        ApplyToSkills(skills);

        WaveManager wave = UnityEngine.Object.FindAnyObjectByType<WaveManager>();
        ApplyToWave(wave);
    }
}
