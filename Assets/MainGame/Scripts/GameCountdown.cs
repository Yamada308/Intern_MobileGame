using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// ゲーム開始前の演出担当。
/// (任意)中央のアイコンをタップ → 3, 2, 1, START! の順に進めて、ゲームを始める。
/// 待っている間はゲームの時間を止め(Time.timeScale = 0)、始まる瞬間に再開するだけ。
/// 見た目は CountdownView、アイコンの待ち受けは StartIconGate が担当する。
/// 傘の遷移(SceneTransition)の最中は、数え始めずに待つ。
/// 注意: この部品は、CountdownView を置いた画面を覆う物とは別のオブジェクトに付けること(見た目を消しても動き続けるため)。
/// </summary>
[DefaultExecutionOrder(-200)]
public class GameCountdown : MonoBehaviour
{
    [SerializeField] CountdownView view;
    [SerializeField] StartIconGate startGate;    // 任意。つなぐと、アイコンをタップするまでカウントダウンを始めない
    [SerializeField] int startFrom = 3;          // 何から数えるか
    [SerializeField] float stepSeconds = 1f;     // 1つ数える時間(秒)
    [SerializeField] string goText = "START!";   // 数え終わりに出す文字
    [SerializeField] float goSeconds = 0.6f;     // 「START!」を見せる時間(ゲームはもう始まっている)
    [SerializeField] float fadeSeconds = 0.4f;   // 背景が消えるまでの時間

    bool holding;
    bool finished;   // 「START!」の表示まで、全部終わったか

    /// カウントダウンの演出が、全部終わったか(「START!」が消えたあと)。それまでは、ポーズを押せないようにする目印
    public bool IsFinished
    {
        get { return finished; }
    }

    /// カウントダウンが終わって、ゲームが始まった瞬間に1回呼ばれる
    public event Action Completed;

    // 他の部品の Update より先に、時間を止めておく
    void Awake()
    {
        if (view == null)
        {
            finished = true;   // 演出がなければ、最初から終わっている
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
        // 傘の遷移が終わるまで待つ(傘の下で、数え始めないように)
        while (SceneTransition.IsBusy) yield return null;

        // アイコンのタップ待ち(つないでいなければ飛ばす)
        if (startGate != null)
        {
            view.ShowText("");
            yield return startGate.WaitForTap();
        }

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
        finished = true;
    }
}
