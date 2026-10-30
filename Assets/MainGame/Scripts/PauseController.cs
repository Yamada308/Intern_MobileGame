using System;
using UnityEngine;

/// <summary>
/// ゲームの一時停止の「状態」を持つ担当(ゲームのシーンに置く)。
/// 止めるのは、ゲームの時間(Time.timeScale)だけ。曲・拍の時計・画面の表示は、Paused / Resumed を聞いた別の部品が動かす
/// (PauseBeatClockLink / PauseMusicLink / PausePanelView)。
/// ・カウントダウン中・時間切れのあと・傘の遷移の最中は、止めない(すでに別の担当が時間を止めているため)
/// ・アプリが裏に回ったときは、自動で止める
/// ・シーンを抜けるときは、必ず時間を元に戻す
/// </summary>
public class PauseController : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] GameTimeLimit timeLimit;    // 時間切れのあとは、止められなくする
    [SerializeField] GameCountdown countdown;    // 任意。つなぐと、「START!」が消えるまでは、止められなくする(曲・拍の時計が動き出す途中で止めないため)

    [Header("設定")]
    [SerializeField] bool pauseOnAppPause = true;   // アプリが裏に回ったとき(ホームボタン・着信など)に、自動で止める

    bool paused;
    bool resuming;   // 再開のカウントダウン中か
    bool locked;

    /// 一時停止したときに呼ばれる
    public event Action Paused;
    /// 再開のカウントダウンが始まったときに呼ばれる(ポーズ画面を閉じる合図。時間はまだ止まったまま)
    public event Action Resuming;
    /// 再開したときに呼ばれる
    public event Action Resumed;

    public bool IsPaused
    {
        get { return paused; }
    }

    /// 再開のカウントダウン中か(この間、時間は止まったまま)
    public bool IsResuming
    {
        get { return resuming; }
    }

    void OnEnable()
    {
        if (timeLimit != null) timeLimit.Finished += Lock;
    }

    void OnDisable()
    {
        if (timeLimit != null) timeLimit.Finished -= Lock;
    }

    void OnDestroy()
    {
        // 止まったまま、次のシーンへ行かないようにする
        if (paused) Time.timeScale = 1f;
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && pauseOnAppPause) Pause();
    }

    void Lock()
    {
        locked = true;
    }

    /// 一時停止する(ポーズボタンから呼ぶ)
    public void Pause()
    {
        if (paused || locked) return;
        if (SceneTransition.IsBusy) return;
        if (countdown != null && !countdown.IsFinished) return;   // 「START!」が消えるまでは、止めない
        if (Time.timeScale <= 0f) return;   // カウントダウン中など、すでに時間が止まっているときは、何もしない

        paused = true;
        Time.timeScale = 0f;
        if (Paused != null) Paused();
    }

    /// 再開のカウントダウンを始める(ポーズ画面を閉じる。時間は、Resume が呼ばれるまで止まったまま)
    public void BeginResume()
    {
        if (!paused || resuming) return;

        resuming = true;
        if (Resuming != null) Resuming();
    }

    /// 再開する(カウントダウンが終わったときや、ホーム・やり直しで移るときに呼ぶ)
    public void Resume()
    {
        if (!paused) return;

        paused = false;
        resuming = false;
        Time.timeScale = 1f;
        if (Resumed != null) Resumed();
    }

    /// 止まっていれば再開、動いていれば一時停止(ポーズボタンを、押すたびに切り替えたいとき)
    public void Toggle()
    {
        if (paused) Resume();
        else Pause();
    }
}
