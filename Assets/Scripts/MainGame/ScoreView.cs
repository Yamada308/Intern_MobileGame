using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// スコアと、正解(○)・不正解(×)の数の表示担当。
/// ・スコアの文字の書き方は、Score Format で変えられる
/// ・○と×は、文字ではなく、ヒエラルキーに置いた Image(アイコン画像)で見せる。画像は Image の Source Image に入れ替えるだけ
/// 点数の計算は知らない(SwipeJudge の仕事)。
///
/// ヒエラルキーの例:
///   ScorePanel                 ← このスクリプト
///   ├─ ScoreText               ← 「スコア 200」
///   ├─ CorrectGroup            ← Horizontal Layout Group
///   │   ├─ CorrectIcon         ← ○の画像(Image)
///   │   └─ CorrectCount        ← 正解の数(TMP)
///   └─ WrongGroup
///       ├─ WrongIcon           ← ×の画像(Image)
///       └─ WrongCount          ← 不正解の数(TMP)
/// </summary>
public class ScoreView : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] SwipeJudge judge;

    [Header("スコア")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] string scoreFormat = "スコア {0}";   // {0} がスコアの数字に入れ替わる

    [Header("正解(○)")]
    [SerializeField] Image correctIcon;              // 画像は Image 側の Source Image で差し替える
    [SerializeField] TMP_Text correctCountText;
    [SerializeField] string correctFormat = "{0}";   // 例: "× {0}" や "{0}回"

    [Header("不正解(×)")]
    [SerializeField] Image wrongIcon;
    [SerializeField] TMP_Text wrongCountText;
    [SerializeField] string wrongFormat = "{0}";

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
        Refresh(judge.Score, judge.CorrectCount, judge.WrongCount);
    }

    void Refresh(int score, int correct, int wrong)
    {
        if (scoreText) scoreText.text = Apply(scoreFormat, score);
        if (correctCountText) correctCountText.text = Apply(correctFormat, correct);
        if (wrongCountText) wrongCountText.text = Apply(wrongFormat, wrong);
    }

    // {0} を数字に入れ替える(書き方を間違えてもエラーにならない)
    string Apply(string format, int value)
    {
        return format.Replace("{0}", value.ToString());
    }
}