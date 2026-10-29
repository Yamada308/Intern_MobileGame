using System;
using UnityEngine;

/// <summary>
/// 持っているグッズから、ゲームの中の効果(収益アップ・アンチ減少)を決める担当(ゲームのシーンに置く)。
/// 所持数は ItemDataSaveManager から読む。効果の使いかた(点数にかける・troll の割合を下げる)は知らない
/// (SwipeJudge と CommentSpawner が、この値を見る)。
/// グッズごとの効果の大きさは、Inspector の表で決める。ゲームが始まるときに1回だけ計算する。
/// ItemDataSaveManager がない(そのシーンだけで試している)ときは、効果なし(1倍)。TitleScene から始めると効く。
/// </summary>
public class GoodsEffect : MonoBehaviour
{
    [Serializable]
    public struct Entry
    {
        public int itemId;      // グッズのID(ItemList.csv の id)
        public float perItem;   // 1個持っているごとの、効果の大きさ(0.01 = 1%)
    }

    [Header("収益アップのグッズ(種類ごとに 1 + 所持数 × perItem 倍。3種類は、かけ算で合わさる)")]
    [SerializeField]
    Entry[] revenueGoods =
    {
        new Entry { itemId = 10, perItem = 0.01f },    // ぬいぐるみ(999個で10.99倍)
        new Entry { itemId = 11, perItem = 0.01f },    // Tシャツ(999個で10.99倍)
        new Entry { itemId = 12, perItem = 0.01f },    // ペンライト(999個で10.99倍)
    };

    [Header("アンチが減るグッズ(所持数 × perItem だけ、アンチの出る割合が減る。3種類を5個ずつ=計15個で半分)")]
    [SerializeField]
    Entry[] antiGoods =
    {
        new Entry { itemId = 13, perItem = 0.0333f },  // アクスタ
        new Entry { itemId = 14, perItem = 0.0333f },  // 缶バッジ
        new Entry { itemId = 15, perItem = 0.0333f },  // キーホルダー
    };
    [SerializeField, Range(0f, 1f)] float maxAntiReduction = 0.9f;   // 減る割合の上限(0.9 = 最大で90%減。アンチが0にならないようにする)

    float revenueMultiplier = 1f;
    float trollRateScale = 1f;

    /// 点数にかける倍率(1 = 効果なし)
    public float RevenueMultiplier
    {
        get { return revenueMultiplier; }
    }

    /// アンチ(troll)の出る割合にかける倍率(1 = 効果なし、0.5 = 半分)
    public float TrollRateScale
    {
        get { return trollRateScale; }
    }

    void Awake()
    {
        Calculate();
    }

    /// 今の所持数から、効果を計算し直す
    public void Calculate()
    {
        revenueMultiplier = 1f;
        trollRateScale = 1f;

        if (ItemDataSaveManager.Instance == null)
        {
            Debug.Log("[GoodsEffect] ItemDataSaveManager がないので、グッズの効果は付きません(TitleScene から始めると効きます)。", this);
            return;
        }

        revenueMultiplier = Product(revenueGoods);

        float antiReduction = Mathf.Min(Sum(antiGoods), maxAntiReduction);
        trollRateScale = 1f - antiReduction;

        Debug.Log("[GoodsEffect] 収益 ×" + revenueMultiplier.ToString("F3") + " / アンチの割合 ×" + trollRateScale.ToString("F3"), this);
    }

    // 表の各グッズについて、(1 + 所持数 × 1個ぶんの効果)を、かけ合わせる
    static float Product(Entry[] entries)
    {
        float total = 1f;
        if (entries == null) return total;

        for (int i = 0; i < entries.Length; i++)
        {
            int count = ItemDataSaveManager.Instance.GetItemCount(entries[i].itemId);
            total *= 1f + count * entries[i].perItem;
        }
        return total;
    }

    // 表の全グッズについて、(所持数 × 1個ぶんの効果)を足す
    static float Sum(Entry[] entries)
    {
        float total = 0f;
        if (entries == null) return total;

        for (int i = 0; i < entries.Length; i++)
        {
            int count = ItemDataSaveManager.Instance.GetItemCount(entries[i].itemId);
            total += count * entries[i].perItem;
        }
        return total;
    }
}
