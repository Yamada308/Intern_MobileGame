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

    [Header("タイミング(任意。未登録なら、いつも天晴の扱い)")]
    [SerializeField] TimingJudge timing;
    [SerializeField, Range(0f, 1f)] float appareRate = 1f;    // 天晴の点数(正解の点数に対する割合)
    [SerializeField, Range(0f, 1f)] float joujouRate = 0.7f;   // 上々の点数(同上)

    [Header("倍率(任意)")]
    [SerializeField] ComboMultiplier multiplier;   // 未登録なら、いつも1倍
    [SerializeField] GoodsEffect goods;            // グッズによる収益アップ。空なら、シーンから自動で探す(なければ、いつも1倍)

    int score;
    int correctCount;
    int wrongCount;

    /// 判定が出たときに呼ばれる(true = 正解)
    public event Action<bool> Judged;

    /// スワイプが判定されたときに呼ばれる(行, スワイプした向き, タイミングの判定)。スワイプの演出用
    public event Action<SwipeableRow, SwipeDirection, TimingGrade> RowSwiped;

    /// タイミングの判定が出たときに呼ばれる(天晴・上々・無念)。表示用
    public event Action<TimingGrade> GradeJudged;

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
        if (timing == null) timing = FindFirstObjectByType<TimingJudge>();
        if (goods == null) goods = FindFirstObjectByType<GoodsEffect>();

        if (multiplier == null)
            Debug.Log("SwipeJudge: Multiplier が未登録なので、倍率はかかりません(いつも1倍)。", this);
    }

    /// SwipeableRow.Swiped に登録して使う
    public void OnSwiped(SwipeableRow row, SwipeDirection dir)
    {
        // 悪いコメントは左(NG)、良いコメントは右(OK)が正解。向きが違えば、タイミングに関係なく無念
        TimingGrade grade = TimingGrade.Munen;
        if (dir == CorrectDirection(row.Tag)) grade = EvaluateTiming(row);

        Apply(grade);
        if (RowSwiped != null) RowSwiped(row, dir, grade);
    }

    /// スーパーチャットを獲得した。金額がそのまま点数になる(連続成功の倍率はかけない)。連続成功には数える 使ってない
    public void ReportSuperChat(int yen, TimingGrade grade)
    {
        score += yen;
        correctCount++;

        if (score > MaxScore) score = MaxScore;

        if (Changed != null) Changed(score, correctCount, wrongCount);
        if (GradeJudged != null) GradeJudged(grade);
        if (Judged != null) Judged(true);
    }

    /// ゲージが放置されて灰色になった(無念と同じ扱い。連続成功が途切れる)
    public void ReportMiss()
    {
        Apply(TimingGrade.Munen);
    }

    // 判定を、点数・連続成功・表示に反映する
    void Apply(TimingGrade grade)
    {
        bool correct = grade != TimingGrade.Munen;

        if (correct)
        {
            // 正解の点数には、天晴・上々の割合と、今の連続成功の倍率をかける(不正解の減点にはかけない)
            float m = 1f;
            if (multiplier != null) m = multiplier.Current;
            float g = 1f;
            if (goods != null) g = goods.RevenueMultiplier;   // グッズで収益アップ(スーパーチャットには、かけない)
            score += Mathf.RoundToInt(correctPoint * RateOf(grade) * m * g);
            correctCount++;
        }
        else
        {
            score += wrongPoint;
            wrongCount++;
        }

        // 上限を超えないようにする
        if (score > MaxScore) score = MaxScore;
        // 0より下にならないようにする
        if (score < 0) score = 0;

        if (Changed != null) Changed(score, correctCount, wrongCount);
        if (GradeJudged != null) GradeJudged(grade);
        if (Judged != null) Judged(correct);
    }

    // この行のゲージのずれから、タイミングの判定を出す(ゲージも判定の担当もなければ天晴)
    TimingGrade EvaluateTiming(SwipeableRow row)
    {
        if (timing == null) return TimingGrade.Appare;

        BeatGauge gauge = row.GetComponentInChildren<BeatGauge>(true);
        return timing.Evaluate(gauge, row.JudgeDelaySeconds);   // スワイプが確定した時刻ではなく、指が触れた時刻で見る
    }

    float RateOf(TimingGrade grade)
    {
        if (grade == TimingGrade.Appare) return appareRate;
        return joujouRate;
    }

    /// このタグのコメントの、正しいスワイプの向き(悪いコメントは左、それ以外は右)
    public SwipeDirection CorrectDirection(string tag)
    {
        if (IsBad(tag)) return SwipeDirection.Left;
        return SwipeDirection.Right;
    }

    bool IsBad(string tag)
    {
        foreach (var t in badTags)
            if (t == tag) return true;
        return false;
    }
}
