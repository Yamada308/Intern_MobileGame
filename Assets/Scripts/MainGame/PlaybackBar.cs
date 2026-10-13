using TMPro;
using UnityEngine;

/// <summary>
/// 再生バー(YouTube風のシークバー)の表示担当。
/// 制限時間の進み具合に合わせて、バーを左から伸ばし、丸いつまみを動かす。
/// 時間は数えない(GameTimeLimit の仕事)。見た目の設計はヒエラルキー側で行う。
///
/// ヒエラルキーの例:
///   PlaybackBar            ← このスクリプト(バー全体の枠)
///   ├─ Track               ← 灰色の細い帯(全体の長さ)
///   │   ├─ Fill            ← 赤い帯(Anchors は stretch-stretch、Left/Right/Top/Bottom は 0)
///   │   └─ Knob            ← 赤い丸(任意。Anchors の Y は中央)
///   └─ TimeText            ← 「0:42 / 3:00」(任意)
/// </summary>
public class PlaybackBar : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] GameTimeLimit timeLimit;

    [Header("バー(Track の子として置く)")]
    [SerializeField] RectTransform fill;     // 進んだ分の帯
    [SerializeField] RectTransform knob;     // つまみ(任意)

    [Header("表示(任意)")]
    [SerializeField] TMP_Text timeText;      // 「経過 / 全体」の文字

    void Update()
    {
        float progress = timeLimit.Progress;

        // 帯の右端を、進み具合の位置まで伸ばす
        Vector2 max = fill.anchorMax;
        max.x = progress;
        fill.anchorMax = max;

        // つまみを、進み具合の位置に置く
        if (knob)
        {
            Vector2 min = knob.anchorMin;
            Vector2 mx = knob.anchorMax;
            min.x = progress;
            mx.x = progress;
            knob.anchorMin = min;
            knob.anchorMax = mx;
            knob.anchoredPosition = new Vector2(0f, knob.anchoredPosition.y);
        }

        if (timeText) timeText.text = Format(timeLimit.Elapsed) + " / " + Format(timeLimit.Duration);
    }

    // 秒を「M:SS」にする
    string Format(float seconds)
    {
        int total = Mathf.FloorToInt(seconds);
        int m = total / 60;
        int s = total % 60;
        return m + ":" + s.ToString("00");
    }
}
