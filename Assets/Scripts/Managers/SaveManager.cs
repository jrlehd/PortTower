using UnityEngine;
using System.IO;

//진행도 파일 저장 및 불러오기
public static class SaveManager
{
    static string GetSavePath()
    {
        return Path.Combine(Application.persistentDataPath, "save.txt");
    }

    public static int LoadSave()
    {
        string path = GetSavePath();
        Debug.Log(path);
        if (File.Exists(path) == false)
        {
            return 0;
        }

        string content = File.ReadAllText(path).Trim();
        if (int.TryParse(content, out int savedStage) == true)
        {
            return savedStage;
        }
        return 0;
    }

    public static void SaveStage(int unlockedStage)
    {
        int currentSaved = LoadSave();
        if (unlockedStage <= currentSaved)
        {
            return;
        }

        string path = GetSavePath();
        File.WriteAllText(path, unlockedStage.ToString());
        Debug.Log($"스테이지 해금 저장 완료: {unlockedStage} ({path})");
    }
}
