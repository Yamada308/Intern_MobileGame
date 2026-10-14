using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 判定の結果(成功・失敗)を聞いて、視聴者数の増減に差をつける担当。
/// 視聴者数そのものの管理は ViewerCounter の仕事。ここは「いくつ増やす・減らすか」を決めて渡すだけ。
/// 2つの効き方がある(どちらも 0 にすれば無効):
///   1. 1回ごとの増減 … 成功で増え(連続成功ほど大きく)、失敗で減る
///   2. 調子による傾向 … 直近の成功率が高いと増えやすく、低いと減りやすい状態になる
/// </summary>
public class ViewerReaction : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] SwipeJudge judge;
    [SerializeField] ViewerCounter viewers;
    [SerializeField] ComboCounter combo;       // 任意。つなぐと、連続成功ほど増える量が大きくなる
    [SerializeField] DeltaPopup deltaPopup;    // 任意。増減した数(+120 など)を視聴者数の近くに出す

    [Header("1回ごとの増減(今の視聴者数に対する割合)")]
    [SerializeField, Range(0f, 0.1f)] float gainPerCorrect = 0.008f;   // 成功1回で増える割合(0.008 = 0.8%)
    [SerializeField, Range(0f, 0.2f)] float lossPerWrong = 0.03f;      // 失敗1回で減る割合(成功より大きくして、失敗を痛くする)
    [SerializeField] float comboBonusPerStreak = 0.1f;                 // 連続成功1回につき、増える量が +10% になる
    [SerializeField] float maxComboBonus = 3f;                         // 増える量の倍率の上限

    [Header("調子による傾向(直近の成功率)")]
    [SerializeField] int recentWindow = 10;                            // 直近いくつの判定を見るか
    [SerializeField, Range(0f, 0.1f)] float maxTrend = 0.01f;          // 全部成功なら +、全部失敗なら -(ViewerCounter の上昇率)

    readonly Queue<bool> recent = new Queue<bool>();
    int recentCorrect;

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
        int delta = CalcDelta(correct);
        if (delta != 0)
        {
            viewers.AddViewers(delta);
            if (deltaPopup != null) deltaPopup.Show(delta);
        }

        UpdateTrend(correct);
    }

    // 今回の判定で増減させる人数
    int CalcDelta(bool correct)
    {
        int current = viewers.Viewers;

        if (correct)
        {
            float bonus = 1f;
            if (combo != null)
            {
                bonus = Mathf.Min(maxComboBonus, 1f + combo.Streak * comboBonusPerStreak);
            }
            int gain = Mathf.RoundToInt(current * gainPerCorrect * bonus);
            if (gainPerCorrect > 0f && gain < 1) gain = 1;   // 少なくとも1人は増える
            return gain;
        }

        int loss = Mathf.RoundToInt(current * lossPerWrong);
        if (lossPerWrong > 0f && loss < 1) loss = 1;         // 少なくとも1人は減る
        return -loss;
    }

    // 直近の成功率から、視聴者の増えやすさ(傾向)を決めて ViewerCounter に伝える
    void UpdateTrend(bool correct)
    {
        if (maxTrend <= 0f || recentWindow <= 0)
        {
            return;
        }

        recent.Enqueue(correct);
        if (correct) recentCorrect++;

        while (recent.Count > recentWindow)
        {
            bool old = recent.Dequeue();
            if (old) recentCorrect--;
        }

        float rate = (float)recentCorrect / recent.Count;       // 0〜1
        float trend = (rate - 0.5f) * 2f * maxTrend;            // 成功率50%で0、100%で +maxTrend、0%で -maxTrend
        viewers.SetTrend(trend);
    }
}
