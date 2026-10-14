using System;
using UnityEngine;

/// <summary>
/// スワイプの良し悪しを判定する担当。
/// 「悪いコメント」のタグ(badTags)を左(NG)に、それ以外を右(OK)に振り分けられたら正解。
/// 結果はスコアと、Judged / Changed イベントで返す。
/// 画面への表示は知らない(ScoreView の仕事)。視聴者数への反映なども、このイベントを使って別スクリプトで行う。
/// </summary>
public class SwipeJudge : MonoBehaviour
{
    [Header("判定")]
    [SerializeField] string[] badTags = { "troll" };   // このタグのコメントは「悪い」(左へスワイプが正解)

    public const int MaxScore = 999999999;   // スコアの上限(9桁)
    int correctPoint = 100;   // stages.json の値で上書きされる(Inspector には出さない)。上書きがないときの初期値
    int wrongPoint = -50;     // 不正解の点数。stages.json の値で上書きされる(Inspector には出さない)

    [Header("倍率(任意)")]
    [SerializeField] ComboMultiplier multiplier;   // 未登録なら、いつも1倍

    int score;
    int correctCount;
    int wrongCount;

    /// 判定が出たときに呼ばれる(true = 正解)
    public event Action<bool> Judged;

    /// スコアや正解数が変わったときに呼ばれる(スコア, 正解数, 不正解数)
    public event Action<int, int, int> Changed;

    public int Score
    {
        get { return score; }
    }

    public int CorrectCount
    {
        get { return correctCount; }
    }

    public int WrongCount
    {
        get { return wrongCount; }
    }

    /// 正解と不正解の点数を変える(ステージの設定から呼ぶ)。不正解は、プラスで渡してもマイナスの点数になる
    public void SetPoints(int correct, int wrong)
    {
        correctPoint = correct;
        wrongPoint = -Mathf.Abs(wrong);
    }

    void Start()
    {
        if (multiplier == null)
            Debug.Log("SwipeJudge: Multiplier が未登録なので、倍率はかかりません(いつも1倍)。", this);
    }

    /// SwipeableRow.Swiped に登録して使う
    public void OnSwiped(SwipeableRow row, SwipeDirection dir)
    {
        bool isBad = IsBad(row.Tag);

        // 悪いコメントは左(NG)、良いコメントは右(OK)が正解
        bool correct;
        if (isBad) correct = dir == SwipeDirection.Left;
        else correct = dir == SwipeDirection.Right;

        if (correct)
        {
            // 正解の点数には、今の連続成功の倍率をかける(不正解の減点にはかけない)
            float m = 1f;
            if (multiplier != null) m = multiplier.Current;
            score += Mathf.RoundToInt(correctPoint * m);
            correctCount++;
        }
        else
        {
            score += wrongPoint;
            wrongCount++;
        }

        // 上限を超えないようにする
        if (score > MaxScore) score = MaxScore;

        if (Changed != null) Changed(score, correctCount, wrongCount);
        if (Judged != null) Judged(correct);
    }

    bool IsBad(string tag)
    {
        foreach (var t in badTags)
            if (t == tag) return true;
        return false;
    }
}
