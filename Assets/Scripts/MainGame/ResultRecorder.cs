using UnityEngine;

/// <summary>
/// 時間切れになった瞬間の結果を、GameResult に書き込む担当(ゲームのシーンに置く)。
/// 集計は SwipeJudge / ComboCounter / ViewerCounter / CoinRewarder がやっている。ここは写し取るだけ。
/// 表示は知らない(リザルトのシーンの ResultView の仕事)。
/// </summary>
public class ResultRecorder : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] GameTimeLimit timeLimit;
    [SerializeField] SwipeJudge judge;
    [SerializeField] ComboCounter combo;
    [SerializeField] ViewerCounter viewers;
    [SerializeField] CoinRewarder coins;   // 未登録なら、獲得コインは0

    void OnEnable()
    {
        timeLimit.Finished += Record;
    }

    void OnDisable()
    {
        timeLimit.Finished -= Record;
    }

    /// 今の結果を GameResult に保存する(ボタンで途中終了するときは、直接呼んでもよい)
    public void Record()
    {
        GameResult.Score = judge.Score;
        GameResult.CorrectCount = judge.CorrectCount;
        GameResult.WrongCount = judge.WrongCount;
        GameResult.BestCombo = combo.Best;
        GameResult.PeakViewers = viewers.Peak;

        GameResult.CoinsEarned = 0;
        if (coins != null) GameResult.CoinsEarned = coins.CalcReward();
    }
}
