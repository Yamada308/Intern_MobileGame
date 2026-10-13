using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// ゲーム開始前のカウントダウン担当(3, 2, 1, START!)。
/// 数える間はゲームの時間を止め(Time.timeScale = 0)、終わったら再開するだけ。
/// 見た目は CountdownView が担当する。
/// 注意: この部品は、CountdownView を置いた画面を覆う物とは別のオブジェクトに付けること(見た目を消しても動き続けるため)。
/// </summary>
[DefaultExecutionOrder(-200)]
public class GameCountdown : MonoBehaviour
{
    [SerializeField] CountdownView view;
    [SerializeField] int startFrom = 3;          // 何から数えるか
    [SerializeField] float stepSeconds = 1f;     // 1つ数える時間(秒)
    [SerializeField] string goText = "START!";   // 数え終わりに出す文字
    [SerializeField] float goSeconds = 0.6f;     // 「START!」を見せる時間(ゲームはもう始まっている)
    [SerializeField] float fadeSeconds = 0.4f;   // 背景が消えるまでの時間

    bool holding;

    /// カウントダウンが終わって、ゲームが始まった瞬間に1回呼ばれる
    public event Action Completed;

    // 他の部品の Update より先に、時間を止めておく
    void Awake()
    {
        if (view == null)
        {
            return;
        }
        holding = true;
        Time.timeScale = 0f;
        view.Show();
    }

    void Start()
    {
        if (view == null)
        {
            return;
        }
        StartCoroutine(Run());
    }

    // シーンを抜けるときに、時間が止まったままにならないようにする
    void OnDestroy()
    {
        if (holding)
        {
            Time.timeScale = 1f;
        }
    }

    IEnumerator Run()
    {
        for (int n = startFrom; n >= 1; n--)
        {
            view.ShowText(n.ToString());
            yield return new WaitForSecondsRealtime(stepSeconds);
        }

        // ここでゲーム開始
        Time.timeScale = 1f;
        holding = false;
        view.ReleaseInput();
        view.ShowText(goText);
        if (Completed != null)
        {
            Completed();
        }

        yield return new WaitForSecondsRealtime(goSeconds);
        yield return view.FadeOut(fadeSeconds);
    }
}
