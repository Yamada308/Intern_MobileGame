using TMPro;
using UnityEngine;

/// <summary>
/// ゲームの結果を、お金に換える担当(ゲームのシーンに置く)。
/// 時間切れになったとき、最終スコアをそのままお金(コイン)として所持金に足して保存する。
/// スコアがマイナスなら 0(減らさない)。
/// スコアの計算(SwipeJudge)や、お金の記録(PlayerMoney)は知らない。
/// </summary>
public class CoinRewarder : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] SwipeJudge judge;
    [SerializeField] GameTimeLimit timeLimit;

    [Header("表示(任意)")]
    [SerializeField] TMP_Text coinText;          // 所持金

    bool paid;   // 支払い済みか(2回払わないため)

    void OnEnable()
    {
        timeLimit.Finished += Pay;
        PlayerMoney.Changed += Refresh;
    }

    void OnDisable()
    {
        timeLimit.Finished -= Pay;
        PlayerMoney.Changed -= Refresh;
    }

    void Start()
    {
        Refresh();
    }

    /// 今のスコアでもらえるお金(マイナスなら 0)。足すことはしない
    public int CalcReward()
    {
        return Mathf.Max(0, judge.Score);
    }

    /// 最終スコアを、所持金に足す(2回目以降は何もしない)
    public void Pay()
    {
        if (paid) return;
        paid = true;
        PlayerMoney.Add(CalcReward());
    }

    void Refresh()
    {
        if (coinText) coinText.text = "所持金 " + PlayerMoney.Money.ToString("N0");
    }
}
