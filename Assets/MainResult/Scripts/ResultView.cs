using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// リザルト画面の表示担当(リザルトのシーンに置く)。
/// GameResult の中身を、文字にして見せるだけ。文字の書き方は Inspector の Format で変えられる({0} が数字に入れ替わる)。
/// 使わない項目は、Text 欄を空にしておけば表示されない。
/// 獲得金額・所持金は、CountUpNumber をつなぐとカウントアップで見せる(つなぐ場合、その項目の Text / Format は使わない)。
/// </summary>
public class ResultView : MonoBehaviour
{
    [Header("最高同時接続数")]
    [SerializeField] TMP_Text peakViewersText;
    [SerializeField] string peakViewersFormat = "{0}人";

    [Header("お金")]
    [SerializeField] TMP_Text coinsEarnedText;
    [SerializeField] string coinsEarnedFormat = "+{0}";
    [SerializeField] CountUpNumber coinsEarnedCountUp;   // 任意。獲得金額を 0 からカウントアップ
    [SerializeField] TMP_Text totalCoinsText;        // 獲得分を足したあとの所持金
    [SerializeField] string totalCoinsFormat = "{0}";
    [SerializeField] CountUpNumber totalCoinsCountUp;    // 任意。獲得前の所持金から、獲得後の所持金までカウントアップ
    [SerializeField] DeltaPopup totalCoinsDelta;         // 任意。所持金の下などに「+獲得金額」を出す(出しっぱなしにするなら Stay Visible をON)

    [Header("スコア(使わないなら空のまま)")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] string scoreFormat = "{0}";

    [Header("正解 / 不正解")]
    [SerializeField] TMP_Text correctText;
    [SerializeField] string correctFormat = "{0}";
    [SerializeField] TMP_Text wrongText;
    [SerializeField] string wrongFormat = "{0}";

    [Header("そのほか")]
    [SerializeField] TMP_Text accuracyText;
    [SerializeField] string accuracyFormat = "正解率 {0}%";
    [SerializeField] TMP_Text bestComboText;
    [SerializeField] string bestComboFormat = "最大 {0} 連続";

    [Header("ランク発表(任意)")]
    [SerializeField] RankReveal reveal;   // つなぐと、発表が終わってからお金のカウントアップを始める
    [Header("演出の順番を、別の部品に任せるとき(任意)")]
    [SerializeField] bool startManually = false;   // ON にすると、お金の数字は、始まる前の数字で待つ。カウントアップは、ShowMoney() を呼ばれたときに始まる(ResultSequence が呼ぶ)

    void Start()
    {
        Show(peakViewersText, peakViewersFormat, GameResult.PeakViewers);
        Show(scoreText, scoreFormat, GameResult.Score);
        Show(correctText, correctFormat, GameResult.CorrectCount);
        Show(wrongText, wrongFormat, GameResult.WrongCount);
        Show(accuracyText, accuracyFormat, GameResult.AccuracyPercent);
        Show(bestComboText, bestComboFormat, GameResult.BestCombo);

        if (startManually)
        {
            // 演出の順番を待つ。いまは、カウントアップを始める前の数字で待つ
            PrepareMoney();
        }
        else if (reveal != null && !reveal.IsDone)
        {
            // 発表の間は、カウントアップを始める前の数字で待つ
            PrepareMoney();
            reveal.Closed += ShowMoney;
        }
        else
        {
            ShowMoney();
        }
    }

    void OnDestroy()
    {
        if (reveal != null) reveal.Closed -= ShowMoney;
    }

    // カウントアップを始める前の数字にそろえておく
    void PrepareMoney()
    {
        int before = Mathf.Max(0, CurrentMoney() - GameResult.CoinsEarned);
        if (coinsEarnedCountUp != null) coinsEarnedCountUp.SetImmediate(0);
        if (totalCoinsCountUp != null) totalCoinsCountUp.SetImmediate(before);
    }

    // 獲得金額と所持金を、同時に見せる(演出の順番を別の部品に任せないときの、ふだんの見せ方)
    public void ShowMoney()
    {
        ShowEarned();
        TransferToTotal();
    }

    // 1. 獲得金額だけを、0 からカウントアップで見せる(所持金は、獲得前のまま待つ)
    public void ShowEarned()
    {
        int earned = GameResult.CoinsEarned;

        if (coinsEarnedCountUp != null) coinsEarnedCountUp.Play(0, earned);
        else Show(coinsEarnedText, coinsEarnedFormat, earned);
    }

    // 2. 所持金を、獲得前から獲得後の金額まで増やす(獲得金額は、そのまま残す)
    public void TransferToTotal()
    {
        int earned = GameResult.CoinsEarned;
        int total = CurrentMoney();
        int before = Mathf.Max(0, total - earned);   // 獲得前の所持金(獲得分はすでに MoneyManager に足されている)

        if (totalCoinsCountUp != null) totalCoinsCountUp.Play(before, total);
        else Show(totalCoinsText, totalCoinsFormat, total);

        if (totalCoinsDelta != null) totalCoinsDelta.Show(earned);
    }

    // 今の所持金(MoneyManager がなければ 0)
    int CurrentMoney()
    {
        if (MoneyManager.Instance == null) return 0;
        return MoneyManager.Instance.Money;
    }

    void Show(TMP_Text target, string format, int value)
    {
        if (target == null) return;
        target.text = format.Replace("{0}", value.ToString("N0", CultureInfo.InvariantCulture));
    }
}
