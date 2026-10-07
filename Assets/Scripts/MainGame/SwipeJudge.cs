using System;
using TMPro;
using UnityEngine;

/// <summary>
/// スワイプの良し悪しを判定する担当。
/// 「悪いコメント」のタグ(badTags)を左(NG)に、それ以外を右(OK)に振り分けられたら正解。
/// 結果はスコアと Judged イベントで返す(視聴者数への反映などは、このイベントを使って別スクリプトで行う)。
/// </summary>
public class SwipeJudge : MonoBehaviour
{
    [Header("判定")]
    [SerializeField] string[] badTags = { "troll" };   // このタグのコメントは「悪い」(左へスワイプが正解)

    [Header("スコア")]
    [SerializeField] int correctPoint = 100;
    [SerializeField] int wrongPoint = -50;

    [Header("表示(任意)")]
    [SerializeField] TMP_Text scoreText;

    int score;
    int correctCount;
    int wrongCount;

    /// 判定が出たときに呼ばれる(true = 正解)
    public event Action<bool> Judged;

    public int Score
    {
        get { return score; }
    }

    void Start()
    {
        Refresh();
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
            score += correctPoint;
            correctCount++;
        }
        else
        {
            score += wrongPoint;
            wrongCount++;
        }

        Refresh();
        if (Judged != null) Judged(correct);
    }

    bool IsBad(string tag)
    {
        foreach (var t in badTags)
            if (t == tag) return true;
        return false;
    }

    void Refresh()
    {
        if (scoreText) scoreText.text = "スコア " + score + "  ○" + correctCount + " ×" + wrongCount;
    }
}
