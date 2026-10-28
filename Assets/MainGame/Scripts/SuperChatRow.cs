using System;
using UnityEngine;

/// <summary>
/// スーパーチャット1行の「3回タップ」のルールを決める担当(ChatRow の Prefab のルートに付ける)。
/// ・1回目: ゲージが満タンになる時刻の前後(通常のスワイプと同じ幅。TimingJudge)でタップ
/// ・2回目以降: 直前のタップから Tap Window Seconds 以内にタップ(拍は関係なく、連打でよい)
/// ・Taps Required 回タップできたら成功(Succeeded)。途中で外すと失敗(Failed。ミスは通常のコメントと同じ扱い)
/// 入力(SuperChatTapInput)、点数(SwipeJudge)、演出は知らない。結果をイベントで知らせるだけ。
/// Setup が呼ばれるまでは、ふつうのスパチャの行として何もしない。
/// </summary>
public class SuperChatRow : MonoBehaviour
{
    [Header("つなぐもの(空なら自動で探す)")]
    [SerializeField] BeatGauge gauge;
    [SerializeField] TimingJudge timing;
    [SerializeField] RowGrayOut grayOut;

    [Header("ルール")]
    [SerializeField, Min(1)] int tapsRequired = 3;
    [SerializeField] float tapWindowSeconds = 0.2f;   // 1回ごとの受付時間(直前のタップから)

    int yen;
    string user;
    bool active;        // Setup されたか
    bool dead;          // 成功・失敗・放置のいずれかで、もう受け付けない
    int tapCount;
    float lastTapTime;
    TimingGrade firstGrade;

    /// 行が、タップで獲得するスパチャとして始まったとき
    public event Action Activated;
    /// タップが受け付けられたとき(何回目か, 1回目のタイミング判定)。演出用
    public event Action<int, TimingGrade> TapAccepted;
    /// 3回タップできたとき(行, 金額, 1回目のタイミング判定)
    public event Action<SuperChatRow, int, TimingGrade> Succeeded;
    /// タップを外したとき(行)。ミスの扱いは、受け取った側が決める
    public event Action<SuperChatRow> Failed;
    /// 成功か失敗で、この行が片付いたとき(波の担当が、片付いたと数えるために使う)
    public event Action Ended;

    public int Yen
    {
        get { return yen; }
    }

    public string User
    {
        get { return user; }
    }

    public int TapsRequired
    {
        get { return tapsRequired; }
    }

    void Awake()
    {
        if (gauge == null) gauge = GetComponentInChildren<BeatGauge>(true);
        if (timing == null) timing = FindFirstObjectByType<TimingJudge>();
        if (grayOut == null) grayOut = GetComponent<RowGrayOut>();
    }

    void OnEnable()
    {
        if (gauge != null) gauge.Missed += OnGaugeMissed;
    }

    void OnDisable()
    {
        if (gauge != null) gauge.Missed -= OnGaugeMissed;
    }

    /// タップで獲得するスパチャの行にする
    public void Setup(string userName, int amountYen)
    {
        user = userName;
        yen = amountYen;
        active = true;
        dead = false;
        tapCount = 0;
        if (Activated != null) Activated();
    }

    /// タップされた(SuperChatTapInput が呼ぶ)
    public void OnTap()
    {
        if (!active || dead) return;
        if (gauge == null) return;

        if (tapCount == 0)
        {
            FirstTap();
            return;
        }
        NextTap();
    }

    void FirstTap()
    {
        BeatGauge.GaugeState state = gauge.State;
        if (state != BeatGauge.GaugeState.Charging && state != BeatGauge.GaugeState.Filled) return;

        TimingGrade grade = TimingGrade.Appare;
        if (timing != null) grade = timing.Evaluate(gauge);

        if (grade == TimingGrade.Munen)
        {
            Fail();
            return;
        }

        firstGrade = grade;
        gauge.Resolve();   // 1回目を取れたら、ゲージは止める(放置の灰色にならないように)
        Accept();
    }

    void NextTap()
    {
        if (Time.unscaledTime - lastTapTime > tapWindowSeconds)
        {
            Fail();
            return;
        }
        Accept();
    }

    // タップを1回ぶん受け付ける。必要な回数に届いたら成功
    void Accept()
    {
        tapCount++;
        lastTapTime = Time.unscaledTime;
        if (TapAccepted != null) TapAccepted(tapCount, firstGrade);

        if (tapCount < tapsRequired) return;

        dead = true;
        if (Succeeded != null) Succeeded(this, yen, firstGrade);
        if (Ended != null) Ended();
    }

    void Fail()
    {
        dead = true;
        if (grayOut != null) grayOut.GrayOut();   // 放置で灰色になったときと同じ見た目にする
        if (Failed != null) Failed(this);
        if (Ended != null) Ended();
    }

    // 1回もタップされないまま、ゲージが放置された(ミスの数え方・片付けは、波の担当がやる)
    void OnGaugeMissed()
    {
        dead = true;
    }

    void Update()
    {
        if (!active || dead) return;
        if (tapCount == 0 || tapCount >= tapsRequired) return;

        // 次のタップが受付時間に間に合わなかった
        if (Time.unscaledTime - lastTapTime > tapWindowSeconds) Fail();
    }
}
