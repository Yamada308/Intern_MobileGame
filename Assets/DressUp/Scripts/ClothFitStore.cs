using System;
using System.Collections.Generic;
using UnityEngine;

//衣装ごとの合わせ位置

[Serializable]
public class ClothFit
{
    public int itemID;        // ItemList.csv の id
    public float offsetX = 0f;
    public float offsetY = 0f;
    public float scale = 1f;
}

[Serializable]
public class ClothFitTable
{
    public List<ClothFit> fits = new();
}

public static class ClothFitStore
{
    static Dictionary<int, ClothFit> cache; // 読み込み

    // エディタで「ドメインリロードなし」設定のとき、再生のたびにキャッシュを捨てる
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => cache = null;

    // 衣装idに対応する補正値を返す。無ければ「補正なし」
    public static ClothFit Get(int itemID)
    {
        EnsureLoaded();
        return cache.TryGetValue(itemID, out var fit) ? fit : new ClothFit { itemID = itemID };
    }

    // JSONを書き換えた後に読み直したいとき用
    public static void Reload() => cache = null;

    static void EnsureLoaded()
    {
        if (cache != null) return;
        cache = new Dictionary<int, ClothFit>();

        // Resources/Data/ClothFitTable.json を読む
        var asset = Resources.Load<TextAsset>("Data/ClothFitTable");

        if (asset == null)
        {
            Debug.LogWarning("ClothFitTable.json が見つかりません。補正なしで表示します。");
            return;
        }

        try
        {
            var table = JsonUtility.FromJson<ClothFitTable>(asset.text);

            if (table?.fits == null) return;

            foreach (var fit in table.fits) cache[fit.itemID] = fit;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"ClothFitTable.json を読めませんでした: {e.Message}");
        }
    }
}