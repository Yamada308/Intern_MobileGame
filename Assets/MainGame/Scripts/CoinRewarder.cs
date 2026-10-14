using TMPro;
using UnityEngine;

/// <summary>
/// ゲームの結果を、お金に換える担当(ゲームのシーンに置く)。
/// 時間切れになったとき、最終スコアをそのままお金として所持金に足す。
/// スコアがマイナスなら 0(減らさない)。
/// スコアの計算(SwipeJudge)や、お金の記録(MoneyManager)は知らない。
/// ※ MoneyManager は TitleScene に置いてある。ゲームのシーンだけで試すときは、そのシーンにも MoneyManager を置く。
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
    }

    void OnDisable()
    {
        timeLimit.Finished -= Pay;
    }

    void Start()
    {
        if (MoneyManager.Instance == null)
        {
            Debug.LogWarning("CoinRewarder: MoneyManager がシーンにありません。お金は入りません。", this);
            return;
        }

        MoneyManager.Instance.OnMoneyChanged += Refresh;
        Refresh(MoneyManager.Instance.Money);
    }

    void OnDestroy()
    {
        if (MoneyManager.Instance != null)
            MoneyManager.Instance.OnMoneyChanged -= Refresh;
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

        if (MoneyManager.Instance == null) return;
        MoneyManager.Instance.Add(CalcReward());
    }

    void Refresh(int money)
    {
        if (coinText) coinText.text = "所持金 " + money.ToString("N0");
    }
}
