using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;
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

[XmlRoot("BalanceConfig")]
public class BalanceConfigData
{
    public TowerBalanceEntry Rook = new TowerBalanceEntry { cost = 10, damage = 12, range = 5f, interval = 2f };
    public TowerBalanceEntry Bishop = new TowerBalanceEntry { cost = 10, damage = 20, range = 4.2f, interval = 2f };
    public TowerBalanceEntry Knight = new TowerBalanceEntry { cost = 10, damage = 1, range = 5f, interval = 0.15f };
    public EnemyBalanceEntry Pawn = new EnemyBalanceEntry { maxHealth = 96, moveSpeed = 0.55f, rewardGold = 10 };
    public EnemyBalanceEntry Boss = new EnemyBalanceEntry { maxHealth = 780, moveSpeed = 0.425f, rewardGold = 10 };
}

//팀원 밸런스 조율 및 데이터 공유용 XML 저장/불러오기 매니저
public static class BalanceXmlManager
{
    static BalanceConfigData cachedConfig;

    public static string GetXmlPath()
    {
        return Path.Combine(Application.persistentDataPath, "balance_config.xml");
    }

    public static BalanceConfigData GetConfig()
    {
        if (cachedConfig == null)
        {
            if (File.Exists(GetXmlPath()) == true)
            {
                LoadXml(false);
            }
            else
            {
                cachedConfig = new BalanceConfigData();
            }
        }
        return cachedConfig;
    }

    public static void SaveXml()
    {
        BalanceConfigData config = GetConfig();
        string path = GetXmlPath();
        XmlSerializer serializer = new XmlSerializer(typeof(BalanceConfigData));
        using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
        {
            serializer.Serialize(writer, config);
        }
        Debug.Log($"밸런스 XML 저장 완료: {path}");
    }

    public static bool LoadXml(bool applyToScene = true)
    {
        string path = GetXmlPath();
        if (File.Exists(path) == false)
        {
            Debug.Log($"밸런스 XML 파일이 없어 기본값을 사용합니다: {path}");
            cachedConfig = new BalanceConfigData();
            return false;
        }

        XmlSerializer serializer = new XmlSerializer(typeof(BalanceConfigData));
        using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
        {
            cachedConfig = serializer.Deserialize(reader) as BalanceConfigData;
        }

        if (cachedConfig == null)
        {
            cachedConfig = new BalanceConfigData();
            return false;
        }

        if (applyToScene == true)
        {
            ApplyToSceneObjects();
        }
        Debug.Log($"밸런스 XML 불러오기 완료: {path}");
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
        if (tower == null)
        {
            return;
        }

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
        if (enemy == null)
        {
            return;
        }

        BalanceConfigData config = GetConfig();
        bool isBoss = enemy.gameObject.name.Contains("Boss");
        EnemyBalanceEntry entry = isBoss ? config.Boss : config.Pawn;

        enemy.maxHealth = entry.maxHealth;
        enemy.moveSpeed = entry.moveSpeed;
        enemy.rewardGold = entry.rewardGold;
    }

    public static void ApplyToSceneObjects()
    {
        TowerBase[] towers = UnityEngine.Object.FindObjectsByType<TowerBase>(FindObjectsSortMode.None);
        for (int i = 0; i < towers.Length; i++)
        {
            ApplyToTower(towers[i]);
        }

        EnemyController[] enemies = UnityEngine.Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
        for (int i = 0; i < enemies.Length; i++)
        {
            ApplyToEnemy(enemies[i]);
            if (enemies[i].currentHealth > enemies[i].maxHealth)
            {
                enemies[i].currentHealth = enemies[i].maxHealth;
            }
        }
    }
}
