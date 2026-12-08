using UnityEngine;
using System.IO;

public static class SaveManager //static 으로 만든 이유는 세이브를 관할하는 스크립트가 여러개면 안되니깐.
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

        string text = File.ReadAllText(path);
        int stage = int.Parse(text);
        return stage;
    }

    public static void SaveStage(int stage)
    {
        int currentClear = LoadSave(); //기존에 클리어한 값을 받아옴

        if (stage <= currentClear)
        {
            return;
        }

        string path = GetSavePath();
        File.WriteAllText(path, stage + "");
    }
}
