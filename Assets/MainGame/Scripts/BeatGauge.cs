using System;
using UnityEngine;

/// <summary>
/// コメント1つぶんのゲージの「時刻」を持つ担当(ゲージの枠に付ける)。見た目は知らない(GaugeArrowsView の仕事)。
/// 始まった拍から、BeatClock の「1本光る間隔(2拍)」ごとに矢印が1本ずつ進み、最後の矢印が光った瞬間(始まりから Length × 間隔 あと)が、スワイプする時刻。
/// 長さ(Length)は矢印の本数(4・6・8 など)。
/// ・Begin / BeginOnNextBeat : ゲージを始める(長さは拍の数。4・6・8・12・14・16)
/// ・Resolve()               : スワイプされた。ゲージはそこで止まる
/// ・SignedErrorSeconds      : 満タンの時刻からの、今のずれ(秒。+ は遅い、− は早い)。判定担当(TimingJudge)が使う
/// 放置されると、満タンから Miss After Seconds 後に灰色(Missed)になる。この秒数は、あとで判定担当が持つ予定の仮の値。
/// 拍の基準は BeatClock だけを見る。
/// </summary>
public class BeatGauge : MonoBehaviour
{
    public enum GaugeState
    {
        Idle,       // まだ始まっていない
        Charging,   // 矢印が増えていく
        Filled,     // 全部点灯した(スワイプの時刻を過ぎるまで)
        Missed,     // 放置されて、灰色になった
        Resolved,   // スワイプされた
    }

    [SerializeField] BeatClock clock;               // 空なら、シーンから自動で探す
    [SerializeField] float missAfterSeconds = 0.30f; // 満タンから、この秒数を過ぎたら放置扱い(判定の上々の幅と同じ)
    [SerializeField] bool missAfterMatchesStep = true;   // ON: 放置扱いまでの秒数を、矢印1本が進む間隔と同じにする(上の秒数は使わない)
    [SerializeField] float minMissAfterSeconds = 0.42f;  // ON のとき、これより短くはしない(判定の「遅い側」の幅 = 上々 + ずれ)

    [Header("試すとき用(Wave の部品ができるまで)")]
    [SerializeField] int testLengthBeats = 0;       // 0 以外なら、付いたらすぐ、この長さで始める(0 なら何もしない)
    [SerializeField] bool testLoop = true;          // 試すとき、灰色になったあと、また始める

    int length;             // 矢印の本数
    int stepBeats = 2;      // 矢印1本が進む間隔(拍)。Begin のとき BeatClock から読む
    double startBeat;       // 始まりの拍の位置
    int litCount;
    GaugeState state = GaugeState.Idle;
    float restartAt;

    /// ゲージが始まったときに呼ばれる(引数は拍の数)
    public event Action<int> Started;
    /// 矢印が増えたときに呼ばれる(点灯している本数)
    public event Action<int> ArrowLit;
    /// 放置されて灰色になったときに呼ばれる
    public event Action Missed;

    public GaugeState State
    {
        get { return state; }
    }

    /// 矢印1本が進む間隔(拍)
    public int StepBeats
    {
        get { return stepBeats; }
    }

    public int Length
    {
        get { return length; }
    }

    public int LitCount
    {
        get { return litCount; }
    }

    /// 満タンの時刻の拍の位置
    public double TargetBeatPosition
    {
        get { return startBeat + length * stepBeats; }
    }

    /// 始まりからの進み(矢印の本数で数える。0 = 始まり、Length = 満タンの時刻。それ以降は超える)
    public double StepProgress
    {
        get
        {
            if (clock == null) return 0.0;
            return (clock.BeatPosition - startBeat) / stepBeats;
        }
    }

    /// 満タンの時刻からの今のずれ(秒。+ は遅い、− は早い)
    public double SignedErrorSeconds
    {
        get
        {
            if (clock == null) return 0.0;
            return (clock.BeatPosition - TargetBeatPosition) * clock.BeatSeconds;
        }
    }

    void Awake()
    {
        if (clock == null) clock = FindFirstObjectByType<BeatClock>();
    }

    void OnEnable()
    {
        if (testLengthBeats > 0) BeginOnNextBeat(testLengthBeats);
    }

    /// 指定した拍の位置から始める
    public void Begin(int lengthBeats, double startBeatPosition)
    {
        if (clock == null) clock = FindFirstObjectByType<BeatClock>();
        if (clock != null) stepBeats = clock.BeatsPerStep;

        length = Mathf.Max(1, lengthBeats);
        startBeat = startBeatPosition;
        litCount = 0;
        state = GaugeState.Charging;
        if (Started != null) Started(length);
    }

    /// 次の拍の頭から始める
    public void BeginOnNextBeat(int lengthBeats)
    {
        if (clock == null) clock = FindFirstObjectByType<BeatClock>();
        if (clock == null) return;

        double next = Math.Floor(clock.BeatPosition) + 1.0;
        Begin(lengthBeats, next);
    }

    /// スワイプされた(ゲージはそこで止まる)
    public void Resolve()
    {
        state = GaugeState.Resolved;
    }

    void Update()
    {
        if (clock == null || !clock.IsRunning) return;

        if (state == GaugeState.Idle || state == GaugeState.Resolved)
        {
            RestartForTest();
            return;
        }

        if (state == GaugeState.Missed)
        {
            RestartForTest();
            return;
        }

        double progress = (clock.BeatPosition - startBeat) / stepBeats;   // 矢印の本数で数えた進み
        int lit = (int)Math.Floor(progress);
        lit = Mathf.Clamp(lit, 0, length);
        if (lit > litCount)
        {
            litCount = lit;
            if (ArrowLit != null) ArrowLit(litCount);
        }

        if (litCount >= length && state == GaugeState.Charging) state = GaugeState.Filled;

        if (state == GaugeState.Filled && SignedErrorSeconds > MissAfter())
        {
            state = GaugeState.Missed;
            restartAt = Time.unscaledTime + 1.0f;
            if (Missed != null) Missed();
        }
    }

    // 満タンから放置扱いになるまでの秒数
    float MissAfter()
    {
        if (!missAfterMatchesStep) return missAfterSeconds;
        if (clock == null) return missAfterSeconds;

        float stepSeconds = stepBeats * clock.BeatSeconds;   // 矢印1本が進む秒数
        return Mathf.Max(stepSeconds, minMissAfterSeconds);
    }

    // 試すときだけ、灰色になって少し待ったら、また始める
    void RestartForTest()
    {
        if (testLengthBeats <= 0 || !testLoop) return;
        if (state != GaugeState.Missed) return;
        if (Time.unscaledTime < restartAt) return;
        BeginOnNextBeat(testLengthBeats);
    }
}
