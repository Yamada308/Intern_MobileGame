using System;
using UnityEngine;

/// <summary>
/// ランク1つぶんの演出の設定。S / A / B で、豪華さを変える。
/// 数字は、Inspector で自由に変えられる(RankEffect の Entries)。
/// </summary>
[Serializable]
public class RankEffectEntry
{
    public string rank = "S";

    [Header("画面の揺れ(ランクが出た瞬間に、一度だけ)")]
    public float shakePower = 1f;            // 揺れの強さの倍率(ScreenShake の Strength に対して。0 で揺らさない)

    [Header("光る輪(ランクの文字の周り)")]
    public bool ring = true;
    public Color ringColor = Color.white;
    public float ringScale = 1f;             // 輪の大きさの倍率
    public float ringPulse = 0.05f;          // 脈打つ幅(0.05 で 5%)
    public float ringSeconds = 2.4f;         // 1回の秒数(大きいほどゆっくり)

    [Header("きらめき(Sparkles を設定したときだけ)")]
    public SparkleStyle sparkle = new SparkleStyle();
    public int burst = 0;                    // ランクが出た瞬間に、中央から散らす数(0 で散らさない)

    [Header("ランク画像のゆれ(Rank Motion を設定したときだけ)")]
    public float bobAmplitude = 0f;          // 上下にふわふわする幅(px)
    public float bobSeconds = 2f;            // 1往復の秒数
    public float pulseAmount = 0f;           // 大きさの脈打ち(0.05 で 5%)
    public float pulseSeconds = 1.6f;        // 1回の秒数

    [Header("背後の放射光(Rays を設定したときだけ)")]
    public bool rays = false;
    public float raysSpin = 20f;             // 1秒あたりの回転角度

    [Header("背景のゆれ(Background Motion を設定したときだけ)")]
    public float bgPulseAmount = 0f;
    public float bgPulseSeconds = 4f;

    /// 初期値(S は強く金色、A はふつうにピンク、B は弱く白)。きらめき・ゆれ・放射光は、初期値では出さない
    public static RankEffectEntry[] Defaults()
    {
        RankEffectEntry s = new RankEffectEntry();
        s.rank = "S";
        s.shakePower = 1.6f;
        s.ring = true;
        s.ringColor = new Color(1f, 0.85f, 0.3f, 1f);
        s.ringScale = 1.15f;
        s.ringPulse = 0.08f;
        s.ringSeconds = 2f;
        s.sparkle.count = 0;

        RankEffectEntry a = new RankEffectEntry();
        a.rank = "A";
        a.shakePower = 1f;
        a.ring = true;
        a.ringColor = new Color(1f, 0.75f, 0.82f, 1f);
        a.ringScale = 1f;
        a.ringPulse = 0.05f;
        a.ringSeconds = 2.4f;
        a.sparkle.count = 0;

        RankEffectEntry b = new RankEffectEntry();
        b.rank = "B";
        b.shakePower = 0.5f;
        b.ring = true;
        b.ringColor = new Color(0.85f, 0.92f, 1f, 0.8f);
        b.ringScale = 0.9f;
        b.ringPulse = 0.03f;
        b.ringSeconds = 3f;
        b.sparkle.count = 0;

        return new RankEffectEntry[] { s, a, b };
    }
}
