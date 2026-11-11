using System;
using UnityEngine;

/// <summary>
/// 曲の「今、何拍目か」を数える担当(ゲームのシーンに置く)。ゲージも演出も判定も、拍の基準はここだけを見る。
/// 曲を鳴らすことは知らない(それは SongStarter の仕事)。StartClock() を呼ばれた瞬間を曲の 0 秒として、止まらない時間(realtime)で数える。
/// ゲームの時間(Time.timeScale)が止まっていても進む。
/// ・BeatPosition : 今の拍の位置(最初の拍の瞬間が 0.0。1.0 で次の拍、2.5 なら 3 拍目の半分)
/// ・BeatPassed   : 拍を通り過ぎるたびに呼ばれる(引数は拍の番号。最初の拍が 0)
/// 曲は BPM 166(InGame.wav)。曲の頭から最初の拍まではほぼ 0 秒。
/// </summary>
public class BeatClock : MonoBehaviour
{
    [Header("曲(bpmは予備の値。実体はsongdataの方へ)")]
    [SerializeField] float bpm = 166f;
    [SerializeField] float firstBeatSeconds = 0f;    // 曲の頭から、最初の拍までの秒数

    [Header("ゲージ")]
    [SerializeField] int beatsPerStep = 2;           // ゲージの矢印が1本光る間隔(拍)。2 なら、2拍ごとに1本

    [Header("調整")]
    [SerializeField] float audioLatencySeconds = 0f; // 曲を鳴らす命令を出してから、実際に音が聞こえるまでの遅れ(秒)。実機で合わせる

    public event Action<int> BeatPassed;

    bool running;
    bool paused;            // 一時停止中か(ポーズ画面)
    double pauseStart;      // 一時停止を始めた時刻(realtime)
    double startTime;       // StartClock() を呼んだ時刻(realtime)
    int lastBeat = -1;

    /// 1拍の長さ(秒)
    public float BeatSeconds
    {
        get { return 60f / bpm; }
    }

    /// ゲージの矢印が1本光る間隔(拍)。未設定(0以下)なら 2
    public int BeatsPerStep
    {
        get
        {
            if (beatsPerStep <= 0) return 2;
            return beatsPerStep;
        }
    }

    public bool IsRunning
    {
        get { return running; }
    }

    /// 一時停止中か
    public bool IsPaused
    {
        get { return paused; }
    }

    // 今の時刻(realtime)。一時停止中は、止めた瞬間のまま
    double Now()
    {
        if (paused) return pauseStart;
        return Time.realtimeSinceStartupAsDouble;
    }

    /// 曲の頭からの秒数(音の遅れを引いた、聞こえている位置)。止まっているときは 0
    public double SongTime
    {
        get
        {
            if (!running) return 0.0;
            return Now() - startTime - audioLatencySeconds;
        }
    }

    /// 今の拍の位置(最初の拍の瞬間が 0.0)。止まっているときは、最初の拍の手前(マイナス)
    public double BeatPosition
    {
        get
        {
            if (!running) return -1.0;
            return (SongTime - firstBeatSeconds) / BeatSeconds;
        }
    }

    /// 曲に合わせて、BPM と最初の拍の位置を決める(曲を変えるときに、StartClock の前に呼ぶ)
    public void Configure(float newBpm, float newFirstBeatSeconds)
    {
        if (newBpm > 0f) bpm = newBpm;
        firstBeatSeconds = newFirstBeatSeconds;
    }

    /// 数え始める(曲を鳴らし始める瞬間に呼ぶ)
    public void StartClock()
    {
        startTime = Time.realtimeSinceStartupAsDouble;
        lastBeat = -1;
        paused = false;
        running = true;
    }

    /// 止める
    public void StopClock()
    {
        running = false;
        paused = false;
    }

    /// 一時停止する(ポーズ画面)。拍の位置は、その場で止まる
    public void Pause()
    {
        if (!running || paused) return;
        paused = true;
        pauseStart = Time.realtimeSinceStartupAsDouble;
    }

    /// 一時停止を終える。止まっていた時間のぶん、基準をずらして、続きから数える
    public void Resume()
    {
        if (!paused) return;
        startTime += Time.realtimeSinceStartupAsDouble - pauseStart;
        paused = false;
    }

    void Update()
    {
        if (!running) return;

        int beat = (int)Math.Floor(BeatPosition);
        while (lastBeat < beat)
        {
            lastBeat++;
            if (lastBeat >= 0 && BeatPassed != null) BeatPassed(lastBeat);
        }
    }
}
