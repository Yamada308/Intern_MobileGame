using System;
using System.IO;
using UnityEngine;

/// <summary>
/// 所持金を覚えておく担当(シーンに置かない静的クラス)。
/// どのシーンからでも同じ所持金が見える。変わるたびに money.json(端末の保存場所)へ書き込むので、アプリを閉じても残る。
/// 初回だけ、Assets/Resources/Data/money.json の中身を初期値として読む。
/// 何を買ったか、などの商品のデータは知らない(ショップ側の仕事)。
/// </summary>
public static class PlayerMoney
{
    public const int MaxMoney = 999999999;   // 所持金の上限(9桁)

    static MoneyData data;

    /// 所持金が変わったときに呼ばれる(画面の更新用)
    public static event Action Changed;

    // エディタで「ドメインリロードなし」で再生しても、前回の状態を引きずらないようにする
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState()
    {
        data = null;
        Changed = null;
    }

    static string SavePath
    {
        get { return Path.Combine(Application.persistentDataPath, "money.json"); }
    }

    /// 今の所持金
    public static int Money
    {
        get
        {
            EnsureLoaded();
            return data.money;
        }
    }

    /// お金を増やす(マイナスの数を渡すと減る。0未満・上限超えにはならない)
    public static void Add(int amount)
    {
        EnsureLoaded();
        long next = (long)data.money + amount;
        if (next < 0) next = 0;
        if (next > MaxMoney) next = MaxMoney;

        data.money = (int)next;
        SaveAndNotify();
    }

    /// お金を使う。足りなければ何もせず false
    public static bool TrySpend(int amount)
    {
        EnsureLoaded();
        if (amount < 0) return false;
        if (data.money < amount) return false;

        data.money -= amount;
        SaveAndNotify();
        return true;
    }

    // 読む順番: 端末の money.json → なければ Resources/Data の money.json(初期値) → なければ 0
    static void EnsureLoaded()
    {
        if (data != null) return;

        data = new MoneyData();
        try
        {
            if (File.Exists(SavePath))
            {
                MoneyData loaded = JsonUtility.FromJson<MoneyData>(File.ReadAllText(SavePath));
                if (loaded != null) data = loaded;
                return;
            }

            TextAsset initial = Resources.Load<TextAsset>("Data/money");
            if (initial != null)
            {
                MoneyData loaded = JsonUtility.FromJson<MoneyData>(initial.text);
                if (loaded != null) data = loaded;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("money.json を読めなかったので、0から始めます: " + e.Message);
        }
    }

    static void SaveAndNotify()
    {
        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(data));
        }
        catch (Exception e)
        {
            Debug.LogWarning("money.json を保存できませんでした: " + e.Message);
        }

        if (Changed != null) Changed();
    }
}
