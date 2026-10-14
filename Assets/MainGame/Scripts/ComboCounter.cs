using System;
using UnityEngine;

/// <summary>
/// 連続成功数を数える担当。
/// スワイプが正解なら +1、不正解なら 0 に戻す。最高記録(Best)も覚える。
/// 判定そのものは知らない(SwipeJudge の Judged を聞くだけ)。表示は ComboView の仕事。
/// </summary>
public class ComboCounter : MonoBehaviour
{
    [SerializeField] SwipeJudge judge;

    int streak;
    int best;

    /// 連続成功数が変わったとき(現在の連続数, 増えたなら true / 途切れたなら false)
    public event Action<int, bool> Changed;

    /// 今の連続成功数
    public int Streak
    {
        get { return streak; }
    }

    /// 最高の連続成功数
    public int Best
    {
        get { return best; }
    }

    void OnEnable()
    {
        judge.Judged += OnJudged;
    }

    void OnDisable()
    {
        judge.Judged -= OnJudged;
    }

    void OnJudged(bool correct)
    {
        if (correct)
        {
            streak++;
            if (streak > best) best = streak;
        }
        else
        {
            streak = 0;
        }

        if (Changed != null) Changed(streak, correct);
    }
}
