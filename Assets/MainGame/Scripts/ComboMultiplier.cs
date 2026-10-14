using System;
using UnityEngine;

/// <summary>
/// 連続成功数に応じた「スコアの倍率」を決める担当。
/// 連続数と倍率の表(tiers)を持ち、今の倍率(Current)を返す。倍率が変わったら Changed で知らせる。
/// スコアの計算(SwipeJudge)や表示(MultiplierView)は知らない。
/// </summary>
public class ComboMultiplier : MonoBehaviour
{
    [Serializable]
    public struct Tier
    {
        public int minCombo;      // この連続数以上
        public float multiplier;  // 倍率
    }

    [Header("つなぐもの")]
    [SerializeField] ComboCounter counter;

    [Header("連続数に応じた倍率(連続数が大きい順に並べる)")]
    [SerializeField]
    Tier[] tiers =
    {
        new Tier { minCombo = 20, multiplier = 3f },
        new Tier { minCombo = 15, multiplier = 2.5f },
        new Tier { minCombo = 10, multiplier = 2f },
        new Tier { minCombo = 5,  multiplier = 1.5f },
        new Tier { minCombo = 0,  multiplier = 1f },
    };

    float last = 1f;

    /// 倍率が変わったときに呼ばれる(新しい倍率)
    public event Action<float> Changed;

    /// 今の倍率
    public float Current
    {
        get { return MultiplierFor(counter.Streak); }
    }

    void OnEnable()
    {
        counter.Changed += OnComboChanged;
    }

    void OnDisable()
    {
        counter.Changed -= OnComboChanged;
    }

    void OnComboChanged(int streak, bool increased)
    {
        float m = MultiplierFor(streak);
        if (Mathf.Approximately(m, last)) return; // 倍率が同じなら知らせない

        last = m;
        if (Changed != null) Changed(m);
    }

    // 連続数に合う倍率。表が空なら 1 倍
    float MultiplierFor(int combo)
    {
        if (tiers == null || tiers.Length == 0) return 1f;

        foreach (var t in tiers)
        {
            if (combo >= t.minCombo) return t.multiplier;
        }
        return tiers[tiers.Length - 1].multiplier;
    }
}
