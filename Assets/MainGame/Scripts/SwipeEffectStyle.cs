using System;
using UnityEngine;

/// <summary>
/// スワイプしたときの演出(梅花と風)の見た目1セット(ChatTheme が持つ。テーマごとに変えられる)。
/// スワイプした向きへ、花びらと風が流れる。左から右(右スワイプ)に進むほど、花びらは少しずつ大きくなって、透明になって消える。
/// 左へスワイプ(アンチ)したときは、同じ動きが左向きになる。
/// 画像が空のときは、仮の花びらと風の形で出す(あとで画像を入れれば差し替わる)。
/// </summary>
[Serializable]
public class SwipeEffectStyle
{
    public bool enabled = true;

    [Header("花びら")]
    public Sprite petalSprite;                              // 空なら、仮の花の形
    public Color[] petalColors;                             // 花びらの色(複数入れると、ランダムに選ぶ)。空なら、薄いピンク
    public int petalCount = 14;                             // 1回のスワイプで出る数
    public float petalStartSize = 30f;                      // 出たときの大きさ(px)
    public float petalEndSize = 70f;                        // 消えるときの大きさ(px)。進むほど大きくなる
    public float petalSpinDegrees = 240f;                   // 回る量(1秒あたり、度)

    [Header("連番画像の演出(風と梅花が1つのアニメーションになっている画像)")]
    public Sprite[] frames;                                 // 右へスワイプしたとき(良いコメント)に再生する。空なら、下の花びらと風の仮の演出
    public Sprite[] framesBad;                              // 左へスワイプしたとき(アンチ)に再生する。空なら、上の画像を左右反転して使う
    public float framesSeconds = 1.2f;                      // 最初から最後までの再生時間(秒)
    public Color framesColor = Color.white;                 // 色をかけるとき(白 = 画像のまま)
    public Rect framesArtArea = new Rect(0.029f, 0.077f, 0.944f, 0.64f);   // 画像の中で、絵が描かれている範囲(0〜1。X, Y は左下から)。絵の高さを行の高さに合わせるのに使う
    public float framesScale = 1f;                          // 大きさの倍率(1 = 絵の高さが、スワイプした行の高さと同じ。縦横比は保つ)
    public bool framesAlignToStart = true;                  // ON: 行の、スワイプする側の端(右なら左端)から始まる / OFF: 行の真ん中に置く
    public bool framesFlip = false;                         // ON: 右用の画像を左右反転して使う
    public bool framesBadFlip = false;                      // ON: アンチ用の専用画像を左右反転して使う(専用画像がないときは、自動で反転するのでこの設定は関係なし)
    public float framesDriftRows = 0.6f;                    // 再生しながら、スワイプの向きに流れる距離(行の幅の何倍か。0 = その場で再生)
    public float framesOffsetY = 0f;                        // 行の縦の真ん中から、縦にずらす量(px)
    public bool petalsWithFrames = false;                   // ON: 連番画像に加えて、花びらと風の仮の演出も出す

    [Header("風")]
    public Sprite windSprite;                               // 空なら、仮の風の筋
    public Color windColor = new Color(1f, 1f, 1f, 0.55f);
    public int windCount = 3;                               // 風の筋の数
    public float windLength = 420f;                         // 筋の長さ(px)

    [Header("動き")]
    public float minSeconds = 1.0f;                         // 出ている時間(秒)。この範囲でばらつく
    public float maxSeconds = 1.4f;
    public float travel = 700f;                             // 進む距離(px)
    public float spreadY = 140f;                            // 上下に散らばる幅(px)
}
