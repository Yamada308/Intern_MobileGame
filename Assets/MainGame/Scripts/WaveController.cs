using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// コメントを「波」(6個のまとまり)で出す担当(ゲームのシーンに置く)。
/// 1. 曲を、決まった長さ(Block Beats)の区切りに分け、区切りの頭で、波を1つずつ出す
///    (早く片付いても、次の区切りの頭まで待つ。灰色のコメントは、次の波が出るときに消える)
/// 2. 波ごとに、WavePlan が決めた長さのゲージ付きで、コメントをまとめて出す
/// 3. 全部のコメントが片付く(スワイプされる・放置されて灰色になる)と、その波は終わり
/// 何のコメントを出すか(CommentSpawner)、ゲージの動き(BeatGauge)、灰色の見た目(RowGrayOut)、判定は知らない。
/// 使うとき: CommentSpawner の Auto Comments は OFF にする(自動の時間流しと、重ならないように)。
/// 時間切れ(Time Limit)になったら、次の波は出さない。
/// </summary>
public class WaveController : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] BeatClock clock;
    [SerializeField] CommentSpawner spawner;
    [SerializeField] WavePlanBase plan;
    [SerializeField] GameTimeLimit timeLimit;    // 任意。時間切れで、次の波を出さなくする
    [SerializeField] SwipeJudge judge;           // 任意。あれば、悪いコメントのゲージを逆向き(右から左)にする

    [Header("区切り")]
    [SerializeField, Min(1)] int blockBeats = 12;      // 1つの波の区切りの長さ(拍)。ここに、波の全部のゲージが収まる長さにする
    [SerializeField, Min(0)] int firstWaveBeat = 2;    // 最初の波が始まる拍(曲の頭から数える)。少し間を置きたいときに

    [Header("スーパーチャット(タップで獲得)")]
    [SerializeField, Range(0f, 1f)] float superChatRate = 0.2f;   // 波ごとに、この確率で、コメント1つをスーパーチャットにする(1 なら毎回出る。試すとき用)

    [Header("並べ方")]
    [SerializeField] bool keepSlotAfterSwipe = false;  // ON: スワイプで消えた場所をあけたままにする(他のコメントが詰まらず、その場に固定される)
    [SerializeField] bool shortestOnTop = true;        // ON: 短いゲージを上に並べる(上から順にスワイプできる)
    [SerializeField] bool fitToBlock = true;           // ON: 最後のゲージが区切りの終わりでちょうど光りきるように、光りきる時刻を均等にばらす
    [SerializeField, Min(0)] int tailMarginBeats = 1;  // 最後のゲージが光りきってから、次の区切りまでの余裕(拍)。遅れてスワイプしても、判定が間に合うように
    [SerializeField, Min(0)] int minGapBeats = 1;      // 光りきる時刻どうしの最低の間隔(拍)。同じ長さがあっても、開始をずらして重ならないようにする。0 なら、ずらさない

    class WaveItem
    {
        public ChatRow row;
        public BeatGauge gauge;
        public bool done;
    }

    readonly List<WaveItem> items = new List<WaveItem>();
    int remaining;
    bool stopped;                 // 時間切れ
    double nextWaveBeat = -1.0;   // 次の波が始まる拍の位置(まだ決まっていなければ -1)

    void Awake()
    {
        if (judge == null) judge = FindFirstObjectByType<SwipeJudge>();   // 空なら、シーンから自動で探す
    }

    void OnEnable()
    {
        if (timeLimit != null) timeLimit.Finished += OnFinished;
    }

    void OnDisable()
    {
        if (timeLimit != null) timeLimit.Finished -= OnFinished;
    }

    void OnFinished()
    {
        stopped = true;
    }

    void Update()
    {
        if (stopped) return;
        if (clock == null || !clock.IsRunning) return;
        if (spawner == null || plan == null) return;

        // 最初の波の始まりは、曲の頭から数える
        if (nextWaveBeat < 0.0) nextWaveBeat = firstWaveBeat;

        // 区切りの頭になったら、波を出す(前の波が残っていても、ここで入れ替える)
        if (clock.BeatPosition >= nextWaveBeat)
        {
            StartWave(nextWaveBeat);
            nextWaveBeat += blockBeats;
        }
    }

    // 指定した拍の頭から始まる波を、まとめて出す
    void StartWave(double startBeat)
    {
        ClearOldRows();

        int[] lengths = plan.NextWave();
        if (shortestOnTop) Array.Sort(lengths);   // 上(先に出す)ほど短いゲージ → 上から下の順に完了する

        // ゲージの長さは矢印の本数。光りきる時刻は「本数 × 1本の間隔(拍)」
        int stepBeats = clock.BeatsPerStep;
        int[] lengthBeats = new int[lengths.Length];
        for (int i = 0; i < lengths.Length; i++) lengthBeats[i] = lengths[i] * stepBeats;
        int[] offsets;   // 重ならないように、開始を遅らせる拍の数
        if (fitToBlock) offsets = WaveTiming.FitToBlock(lengthBeats, blockBeats, tailMarginBeats, minGapBeats);
        else offsets = WaveTiming.StartOffsets(lengthBeats, minGapBeats);

        int lastEnd = 0;
        for (int i = 0; i < lengths.Length; i++)
        {
            int end = offsets[i] + lengthBeats[i];
            if (end > lastEnd) lastEnd = end;
        }
        if (lastEnd > blockBeats - tailMarginBeats)
        {
            Debug.LogWarning("WaveController: 波の最後のゲージが " + lastEnd + " 拍で光りきり、区切り(" + blockBeats + " 拍)に収まりません。Block Beats を大きくするか、長さを短くしてください。", this);
        }

        // この波にスーパーチャットを入れるか、入れるなら何番目か
        int superIndex = -1;
        if (Random.value < superChatRate) superIndex = Random.Range(0, lengths.Length);

        items.Clear();
        for (int i = 0; i < lengths.Length; i++)
        {
            ChatRow row = null;
            if (i == superIndex) row = spawner.PostSuperRow();
            if (row == null) row = spawner.PostNext();
            if (row == null) continue;

            WaveItem item = new WaveItem();
            item.row = row;
            item.gauge = row.GetComponentInChildren<BeatGauge>(true);
            items.Add(item);

            // 出てくる短いアニメーション(上の行から順に、少しずつ遅れて出る)
            RowEnter enter = row.GetComponent<RowEnter>();
            if (enter == null) enter = row.gameObject.AddComponent<RowEnter>();
            enter.Play(i);

            if (item.gauge == null)
            {
                Debug.LogWarning("WaveController: ChatRow の Prefab に BeatGauge がありません。", row);
                item.done = true;
                continue;
            }

            SwipeableRow swipe = row.GetComponent<SwipeableRow>();
            if (swipe != null) swipe.KeepSlot = keepSlotAfterSwipe;

            GaugeArrowsView arrowsView = row.GetComponentInChildren<GaugeArrowsView>(true);
            if (arrowsView != null && judge != null && swipe != null)
            {
                arrowsView.SetDirection(judge.CorrectDirection(swipe.Tag));
            }

            item.gauge.Begin(lengths[i], startBeat + offsets[i]);
            Watch(item);
        }

        remaining = 0;
        for (int i = 0; i < items.Count; i++)
        {
            if (!items[i].done) remaining++;
        }
    }

    // スワイプされるか、灰色になったら、その行は片付いたことにする
    void Watch(WaveItem item)
    {
        SwipeableRow swipe = item.row.GetComponent<SwipeableRow>();
        if (swipe != null) swipe.Swiped += (r, d) => Finish(item);

        // スーパーチャットは、3回タップできたか、途中で外したときに片付く
        SuperChatRow superRow = item.row.GetComponent<SuperChatRow>();
        if (superRow != null) superRow.Ended += () => Finish(item);
        item.gauge.Missed += () =>
        {
            // 放置は無念と同じ扱い(時間切れのあとは数えない)
            if (!stopped && judge != null) judge.ReportMiss();
            Finish(item);
        };
    }

    void Finish(WaveItem item)
    {
        if (item.done) return;
        item.done = true;
        item.gauge.Resolve();   // 灰色のとき(Missed)は、この呼び出しで状態が Resolved になるが、見た目はそのまま
        remaining--;
    }

    // 前の波の行(灰色で残っているもの)を消す
    void ClearOldRows()
    {
        for (int i = 0; i < items.Count; i++)
        {
            items[i].done = true;   // 消えていく行の通知が、新しい波の数え方に混ざらないようにする
            if (items[i].row == null) continue;

            RowExit exit = items[i].row.GetComponent<RowExit>();
            if (exit == null) exit = items[i].row.gameObject.AddComponent<RowExit>();
            exit.Play();   // 灰色の行は動いて消える。見えない行は、すぐ消える
        }
        items.Clear();
    }
}
