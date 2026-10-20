using System.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

//着せ替えの保存データを持てる形


//1つの衣装の装備データ
[Serializable]
public class EquippedEntry
{
    public string category;
    public int itemID;
}

//1コーデ
[Serializable]
public class OutFitData
{
    public string name = "コーデ1";
    public List<EquippedEntry> items = new();
}

//ファイル全体
[Serializable]
public class OutFitSaveData
{
    public int version = 2;
    public int currentIndex = 0;
    public List<OutFitData> outfits = new();
}

//読み書きを担当する(オブジェクトには就けない！)
public class OutFitSaveStore
{
    public static readonly int[] DefaultItemIDs = { 4, 5, 6 };

    // 保存場所
    //  ・エディタ:Assets/Resources/Data/OutFitData.json(手で編集できる)
    //  ・実機ビルド:persistentDataPath(Assets内は実機では書き込めないため)
    static string FilePath =>
#if UNITY_EDITOR
        Path.Combine(Application.dataPath, "Resources", "Data", "OutFitData.json");
#else
        Path.Combine(Application.persistentDataPath, "OutFitData.json");
#endif

    //奇蹄類sh層のid一覧を返す。保存データがないときはデフォルト衣装
    public static IReadOnlyList<int> LoadEquippedIds()
    {
        var data = Load();

        //一度も保存されていなばあイ
        if (data.outfits.Count == 0)
        {
            return DefaultItemIDs;
        }

        return Current(data).items.Select(equals => equals.itemID).ToList();
    }


    //読み込んミ
    public static OutFitSaveData Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new OutFitSaveData();
            var data = JsonUtility.FromJson<OutFitSaveData>(File.ReadAllText(FilePath));
            return data ?? new OutFitSaveData();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"着せ替えデータを読めませんでした: {e.Message}");
            return new OutFitSaveData();
        }
    }

    //保存
    public static void Save(OutFitSaveData data)
    {
        Debug.Log($"保存先: {FilePath}");

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true)); // true = 読みやすく整形
        }
        catch (Exception e)
        {
            Debug.LogError($"着せ替えデータを保存できませんでした: {e.Message}");
        }
    }

    // 今選んでいるコーデを返す。1つも無ければ作る。番号がはみ出していたら直す
    public static OutFitData Current(OutFitSaveData data)
    {
        if (data.outfits.Count == 0)
            data.outfits.Add(new OutFitData());

        data.currentIndex = Mathf.Clamp(data.currentIndex, 0, data.outfits.Count - 1);
        return data.outfits[data.currentIndex];
    }
}
