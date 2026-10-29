using System.Collections;
using UnityEngine;

/// <summary>
/// ポーズからの再開で、「3、2、1」と数えてから、ゲームを続きから動かす担当(ゲームのシーンに置く)。
/// 数字の見た目は、ゲーム開始のカウントダウンと同じ CountdownView を使う(START! は出さない)。
/// 数えている間は、ポーズ画面を閉じて、ゲームの時間・曲・拍の時計は止めたまま。数え終わった瞬間に、全部が続きから動く。
/// ポーズの状態そのもの(PauseController)や、ボタン・画面の表示は知らない。
/// 使い方: メニューの「ゲーム再開」ボタンの OnClick に、Begin をつなぐ。
/// </summary>
public class PauseResumeCountdown : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] PauseController pause;
    [SerializeField] CountdownView view;   // ゲーム開始のカウントダウンと同じもの

    [Header("設定")]
    [SerializeField] int startFrom = 3;          // 何から数えるか
    [SerializeField] float stepSeconds = 1f;     // 1つ数える時間(秒)
    [SerializeField] float fadeSeconds = 0.3f;   // 数え終わってから、背景が消えるまでの時間

    bool running;

    /// 再開のカウントダウンを始める(「ゲーム再開」ボタンから呼ぶ)
    public void Begin()
    {
        if (running) return;
        if (pause == null || view == null) return;
        if (!pause.IsPaused || pause.IsResuming) return;

        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        running = true;

        pause.BeginResume();   // ポーズ画面を閉じる(時間はまだ止まったまま)
        view.Show();

        for (int n = startFrom; n >= 1; n--)
        {
            view.ShowText(n.ToString());
            yield return new WaitForSecondsRealtime(stepSeconds);
        }

        // 数え終わり: ここで、時間・曲・拍の時計が続きから動く
        view.ShowText("");   // 数字は消す(START! は出さない)
        pause.Resume();
        view.ReleaseInput();
        yield return view.FadeOut(fadeSeconds);

        running = false;
    }
}
