using System;
using UnityEngine;

/// <summary>ゲージの色(拍の長さごと)</summary>
[Serializable]
public class GaugeColorEntry
{
    public int beats = 4;          // 何拍のゲージか
    public Color color = Color.white;
}

/// <summary>
/// 拍ごとの演出の見た目1セット(ChatTheme が持つ。スタイルごとに変えられる)。
/// 演出を足したくなったら、ここに項目を足して、それを読む部品(BeatPulse など)を作る。
/// 画像が空の演出は出ない(そのスタイルでは使わない、ということ)。
/// </summary>
[Serializable]
public class BeatStyle
{
    [Header("UI の縮み(拍の瞬間に縮んで、戻る)")]
    public bool pulse = true;
    [Range(0f, 0.3f)] public float pulseShrink = 0.06f;    // 縮む量(0.06 で 6%)
    public float pulseSeconds = 0.25f;                     // 元の大きさへ戻るまでの時間
    public int pulseEveryBeats = 1;                        // 何拍ごとに縮むか(1 = 毎拍)

    [Header("波紋(拍の瞬間に、中心から広がる)")]
    public Sprite rippleSprite;                            // 空なら、波紋は出ない(丸い輪の画像など)
    public Color rippleColor = new Color(1f, 1f, 1f, 0.6f);
    public float rippleSize = 400f;                        // 広がる前の大きさ(px)
    public float rippleStartScale = 0.3f;
    public float rippleEndScale = 2.2f;
    public float rippleSeconds = 0.6f;
    public int rippleEveryBeats = 1;                       // 何拍ごとに出すか

    [Header("ゲージ(矢印)")]
    public Sprite gaugeArrowSprite;                        // 空なら、仮の三角形
    public float gaugeArrowMaxSize = 48f;                  // 矢印1本の最大の大きさ(px)。本数が多いときは、枠に収まるよう小さくなる
    public Color gaugeOffColor = new Color(1f, 1f, 1f, 0.25f);      // まだ点灯していない矢印
    public Color gaugeLitColor = new Color(1f, 0.85f, 0.3f, 1f);    // 点灯した矢印(下の拍ごとの色がないとき)
    public GaugeColorEntry[] gaugeColorsByBeats;           // 拍の長さごとの色(4拍と8拍で色を変える、など)。ない長さは上の色
    public bool gaugeLeaveTrail = false;                   // OFF: 光るのは1本だけで、左から右へ移る / ON: 通ったあとも点灯が残る
    public Color gaugeMissColor = new Color(0.55f, 0.55f, 0.55f, 0.8f);  // 放置されて灰色になったとき

    [Header("ゲージ(連番画像。入れると、上の矢印の代わりにこれを再生する)")]
    public Sprite[] arrowSeqGood4;                         // 良いコメント 4本のゲージ(画像は、光っている矢印が1本目、2本目…の順に4枚)
    public Sprite[] arrowSeqGood6;                         // 良いコメント 6本
    public Sprite[] arrowSeqGood8;                         // 良いコメント 8本
    public Sprite[] arrowSeqBad4;                          // アンチ 4本(右向きの絵のまま入れる。左右反転は自動)
    public Sprite[] arrowSeqBad6;
    public Sprite[] arrowSeqBad8;
    public Color arrowSeqColor = Color.white;              // 色をかけるとき(白 = 画像のまま)
    public float arrowSeqWaitAlpha = 0.4f;                 // 最初の1拍(まだ光り始める前)の、1本目の絵の濃さ(0 = 出さない)
    public float arrowSeqScale = 1f;                       // 大きさの倍率(1 = ゲージの枠の高さに合わせる)

    /// 拍の長さ(矢印の本数)に合う連番画像を返す。ない(空の)ときは null。アンチ用が空なら、良いコメント用で代用する
    public Sprite[] GetArrowSequence(int beats, bool bad)
    {
        Sprite[] good = null;
        Sprite[] badSet = null;
        if (beats == 4) { good = arrowSeqGood4; badSet = arrowSeqBad4; }
        if (beats == 6) { good = arrowSeqGood6; badSet = arrowSeqBad6; }
        if (beats == 8) { good = arrowSeqGood8; badSet = arrowSeqBad8; }

        if (bad && badSet != null && badSet.Length > 0) return badSet;
        if (good != null && good.Length > 0) return good;
        return null;
    }

    /// 拍の長さに合う、点灯の色を返す
    public Color GetLitColor(int beats)
    {
        if (gaugeColorsByBeats != null)
        {
            for (int i = 0; i < gaugeColorsByBeats.Length; i++)
            {
                if (gaugeColorsByBeats[i] != null && gaugeColorsByBeats[i].beats == beats) return gaugeColorsByBeats[i].color;
            }
        }
        return gaugeLitColor;
    }
}
