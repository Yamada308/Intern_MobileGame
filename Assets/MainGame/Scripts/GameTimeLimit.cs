using System;
using UnityEngine;

/// <summary>
/// ゲームの制限時間を数える担当。
/// 経過時間・残り時間・進み具合(0〜1)を持ち、時間切れで Finished を知らせるだけ。
/// 表示(PlaybackBar)や、シーンの切り替え(SceneChanger)は知らない。
/// </summary>
public class GameTimeLimit : MonoBehaviour
{
    float durationSeconds = 60f;                    // 制限時間(秒)。stages.json の値で上書きされる(Inspector には出さない)
    [SerializeField] bool autoStart = true;         // 再生と同時に数え始めるか

    float elapsed;
    bool running;

    /// 時間切れになったときに1回だけ呼ばれる
    public event Action Finished;

    public float Duration
    {
        get { return durationSeconds; }
    }

    public float Elapsed
    {
        get { return elapsed; }
    }

    public float Remaining
    {
        get { return Mathf.Max(0f, durationSeconds - elapsed); }
    }

    /// 進み具合(0 = 始まり、1 = 時間切れ)
    public float Progress
    {
        get
        {
            if (durationSeconds <= 0f) return 1f;
            return Mathf.Clamp01(elapsed / durationSeconds);
        }
    }

    public bool IsRunning
    {
        get { return running; }
    }

    void Start()
    {
        if (autoStart) running = true;
    }

    void Update()
    {
        if (!running) return;

        elapsed += Time.deltaTime;
        if (elapsed >= durationSeconds)
        {
            elapsed = durationSeconds;
            running = false;
            if (Finished != null) Finished();
        }
    }

    /// 制限時間を変える(ステージの設定から呼ぶ)
    public void SetDuration(float seconds)
    {
        durationSeconds = Mathf.Max(1f, seconds);
    }

    /// 数え始める(autoStart を OFF にしたときに、ボタンやイベントから呼ぶ)
    public void StartTimer()
    {
        running = true;
    }

    /// 一時停止
    public void Pause()
    {
        running = false;
    }
}
