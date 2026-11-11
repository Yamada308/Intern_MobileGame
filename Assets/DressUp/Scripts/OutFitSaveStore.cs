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
    public string category;     ///アイテムのカテゴリ名
    public int itemID;          //アイテムID
}

//1コーデ
[Serializable]
public class OutFitData
{
    public string name = "コーデ1";                //コーデ名
    public List<EquippedEntry> items = new();      //装備アイテム一覧
}

//ファイル全体データ
[Serializable]
public class OutFitSaveData
{
    public int version = 2;                         //セーブデータの形式バージョン
    public int currentIndex = 0;                    //今選んでいるコーデがoutfitsの何番目か
    public List<OutFitData> outfits = new();        //登録されているデータ
}

//読み書きを担当する(オブジェクトには就けない！)
public class OutFitSaveStore
{
    public static readonly int[] DefaultItemIDs = { 20,21,22 };

    public static bool IsDefaultItem(int id) => Array.IndexOf(DefaultItemIDs, id) >= 0;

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

        //一度も保存されていなければデフォルトを返す
        if (data.outfits.Count == 0)
        {
            return DefaultItemIDs;
        }

        //現在選択中の着せ替えを取り出す
        return Current(data).items.Select(equals => equals.itemID).ToList();
    }


    //読み込んミ
    public static OutFitSaveData Load()
    {
        try
        {
            //ファイルがまだ存在しないなら空を返す
            if (!File.Exists(FilePath))
            {
                return new OutFitSaveData();
            }

            //ファイルの中身を読み込んでOutFitSaveDataに復元
            var data = JsonUtility.FromJson<OutFitSaveData>(File.ReadAllText(FilePath));
            
            return data ?? new OutFitSaveData();
        }
        catch (Exception e)
        {
            //デバックログ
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
            //保存先のフォルダがなければ作成する
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
           
            //dataをjsonに変換して書きこm
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true)); // true = 読みやすく整形
        }
        catch (Exception e)
        {
            Debug.LogError($"着せ替えデータを保存できませんでした: {e.Message}");
        }
    }

    // 着せ替えデータを削除する
    public static void Clear()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }

#if UNITY_EDITOR
            // エディタではAssets内のjsonなので.metaも一緒に消しておく
            string meta = FilePath + ".meta";
            if (File.Exists(meta))
            {
                File.Delete(meta);
            }
#endif
            Debug.Log("着せ替えデータを削除しました");
        }
        catch (Exception e)
        {
            Debug.LogError($"着せ替えデータを削除できませんでした...: {e.Message}");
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

    //保存されている配信画面の番号を返す0(無)ならデフォルト
    public static int LoadScreenItemId()
    {
        //セーブファイルの読み込み
        var data = Load();

        //未保存なら　0を返す
        if(data.outfits.Count == 0)
        {
            return 0;
        }

        //現在のコーデの装備内から、カテゴリを探す
        var entry = Current(data).items.Find(e => e.category == ItemCategory.ScreenCustomization.ToString());

        return entry != null ? entry.itemID : 0;
    }
}
