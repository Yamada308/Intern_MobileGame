using System;
using UnityEngine;

/// <summary>
/// ゲーム中の決まった時刻(30秒・60秒など)に、そのときのコンボ数を見て、曲の State(Wwise)を切り替える担当(ゲームのシーンに置く)。
/// 例: 30秒の時点で 20 コンボ以上なら「青」、さらに 60秒の時点で 30 コンボ以上なら「赤」。
/// 時刻は GameTimeLimit の経過時間(ポーズ中は進まない)、コンボは ComboCounter の今の連続数を見る。
/// 曲を鳴らすこと(SongStarter)や、State の中身(Wwise 側の曲の切り替え)は知らない。
/// 切り替えるのは、今鳴らしている曲が Active Songs に入っているときだけ(ステージではなく、曲で決める。ランクで曲が変わっても合う)。
/// 何秒に・何コンボで・どの State か、は Inspector の表で決める(コードは変えない)。
/// </summary>
public class ComboMusicBranch : MonoBehaviour
{
    [Serializable]
    public class Checkpoint
    {
        public float atSeconds = 30f;        // ゲームが始まってから、何秒の時点で調べるか
        public int minCombo = 20;            // この連続数以上なら、State を切り替える
        public AK.Wwise.State state;         // 切り替える State(例: InGame_State の Stage3_Sequence_30)
        public bool requirePrevious = false; // ON: 1つ前の項目が成功していたときだけ、調べる(青になっていないと、赤へは行けない)
        public float applyDelaySeconds = 0f; // 条件に合ったあと、State を切り替えるまで待つ秒数。曲の切り替え位置(Wwise の合図)に合わせたいときに使う。0 ならすぐ
    }

    [Header("つなぐもの")]
    [SerializeField] GameTimeLimit timeLimit;
    [SerializeField] ComboCounter combo;
    [SerializeField] SongStarter songStarter;   // 今の曲を読む

    [Header("切り替えの対象にする曲(空なら、どの曲でも動く)")]
    [SerializeField] SongData[] activeSongs;

    [Header("切り替えの表(時刻の早い順に並べる)")]
    [SerializeField] Checkpoint[] checkpoints;

    bool[] checkedFlags;   // その項目を、もう調べたか
    bool[] reached;        // その項目が、成功したか
    float[] applyAt;       // その項目の State を切り替える時刻(ゲームの経過秒)。まだなければ -1
    bool decided;   // 今の曲が対象かどうかを、もう決めたか
    bool active;

    /// 成功した項目の数(0 = 通常のまま、1 = 1つ目まで成功、2 = 2つ目まで成功)。エンディングの分岐などに使える
    public int ReachedCount
    {
        get
        {
            int count = 0;
            if (reached == null) return count;
            for (int i = 0; i < reached.Length; i++)
            {
                if (reached[i]) count++;
            }
            return count;
        }
    }

    void Awake()
    {
        if (timeLimit == null) timeLimit = FindFirstObjectByType<GameTimeLimit>();
        if (combo == null) combo = FindFirstObjectByType<ComboCounter>();
        if (songStarter == null) songStarter = FindFirstObjectByType<SongStarter>();
    }

    void Start()
    {
        int length = 0;
        if (checkpoints != null) length = checkpoints.Length;
        checkedFlags = new bool[length];
        reached = new bool[length];
        applyAt = new float[length];
        for (int i = 0; i < length; i++) applyAt[i] = -1f;
    }

    void Update()
    {
        if (timeLimit == null || combo == null || checkpoints == null) return;
        if (!timeLimit.IsRunning) return;

        // 曲が決まってから(カウントダウンのあと)、対象かどうかを1回だけ決める
        if (!decided)
        {
            if (!DecideActive()) return;
        }
        if (!active) return;

        float elapsed = timeLimit.Elapsed;
        for (int i = 0; i < checkpoints.Length; i++)
        {
            if (checkedFlags[i]) continue;
            if (elapsed < checkpoints[i].atSeconds) continue;

            checkedFlags[i] = true;
            Evaluate(i);
        }

        // 待っていた State の切り替えを、時刻になったものから実行する
        for (int i = 0; i < checkpoints.Length; i++)
        {
            if (applyAt[i] < 0f) continue;
            if (elapsed < applyAt[i]) continue;

            applyAt[i] = -1f;
            Apply(i);
        }
    }

    // 今の曲が、切り替えの対象か決める。曲がまだ決まっていなければ false(あとでもう一度)
    bool DecideActive()
    {
        SongData song = null;
        if (songStarter != null) song = songStarter.CurrentSong;
        if (song == null) return false;

        decided = true;
        active = false;

        if (activeSongs == null || activeSongs.Length == 0)
        {
            active = true;
            return true;
        }

        for (int i = 0; i < activeSongs.Length; i++)
        {
            if (activeSongs[i] == song) active = true;
        }
        return true;
    }

    // その項目の条件を調べて、合えば State を切り替える
    void Evaluate(int index)
    {
        Checkpoint cp = checkpoints[index];

        if (cp.requirePrevious && index > 0 && !reached[index - 1])
        {
            Debug.Log("[ComboMusicBranch] " + cp.atSeconds + "秒: 1つ前が成功していないので、切り替えません。", this);
            return;
        }

        int streak = combo.Streak;
        if (streak < cp.minCombo)
        {
            Debug.Log("[ComboMusicBranch] " + cp.atSeconds + "秒: コンボ " + streak + " (必要 " + cp.minCombo + ")。切り替えません。", this);
            return;
        }

        reached[index] = true;
        Debug.Log("[ComboMusicBranch] " + cp.atSeconds + "秒: コンボ " + streak + " (必要 " + cp.minCombo + ")。" + cp.applyDelaySeconds + " 秒後に State を切り替えます。", this);

        if (cp.applyDelaySeconds <= 0f)
        {
            Apply(index);
            return;
        }
        applyAt[index] = timeLimit.Elapsed + cp.applyDelaySeconds;
    }

    // State を切り替える
    void Apply(int index)
    {
        Checkpoint cp = checkpoints[index];
        if (cp.state != null && cp.state.IsValid()) cp.state.SetValue();
        Debug.Log("[ComboMusicBranch] " + (timeLimit.Elapsed).ToString("F1") + "秒: State を切り替えました(" + cp.atSeconds + "秒の項目)。", this);
    }
}
