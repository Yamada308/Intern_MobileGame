using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// スコアと、正解(○)・不正解(×)の数の表示担当。
/// ・スコアの文字の書き方は、Score Format で変えられる
/// ・スコアをカウントアップで見せたいときは、Score Count Up に CountUpNumber をつなぐ(書き方は CountUpNumber の Format 側で決める)
/// ・○と×は、文字ではなく、ヒエラルキーに置いた Image(アイコン画像)で見せる。画像は Image の Source Image に入れ替えるだけ
/// </summary>
public class ScoreView : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] SwipeJudge judge;

    [Header("スコア")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] string scoreFormat = "スコア {0}";   // {0} がスコアの数字に入れ替わる
    [SerializeField] CountUpNumber scoreCountUp;         // 任意。つなぐと、スコアがカウントアップする(その場合 Score Text / Format は使わない)
    [SerializeField] DeltaPopup scoreDelta;              // 任意。つなぐと、増えた分(+100 など)を数字の近くに出す

    [Header("正解(○)")]
    [SerializeField] Image correctIcon;              // 画像は Image 側の Source Image で差し替える
    [SerializeField] TMP_Text correctCountText;
    [SerializeField] string correctFormat = "{0}";   // 例: "× {0}" や "{0}回"

    [Header("不正解(×)")]
    [SerializeField] Image wrongIcon;
    [SerializeField] TMP_Text wrongCountText;
    [SerializeField] string wrongFormat = "{0}";

    int lastScore;   // 前回のスコア(増減を出すために覚えておく)

    void OnEnable()
    {
        judge.Changed += Refresh;
    }

    void OnDisable()
    {
        judge.Changed -= Refresh;
    }

    void Start()
    {
        lastScore = judge.Score;
        if (scoreCountUp != null) scoreCountUp.SetImmediate(judge.Score);
        Refresh(judge.Score, judge.CorrectCount, judge.WrongCount);
    }

    void Refresh(int score, int correct, int wrong)
    {
        int diff = score - lastScore;
        lastScore = score;
        if (scoreDelta != null && diff != 0) scoreDelta.Show(diff);

        if (scoreCountUp != null)
        {
            scoreCountUp.CountTo(score);
        }
        else if (scoreText)
        {
            scoreText.text = Apply(scoreFormat, score);
        }
        if (correctCountText) correctCountText.text = Apply(correctFormat, correct);
        if (wrongCountText) wrongCountText.text = Apply(wrongFormat, wrong);
    }

    // {0} を、3桁ごとにカンマを入れた数字(例: 1,234,567)に入れ替える(書き方を間違えてもエラーにならない)
    string Apply(string format, int value)
    {
        return format.Replace("{0}", value.ToString("N0", CultureInfo.InvariantCulture));
    }
}
