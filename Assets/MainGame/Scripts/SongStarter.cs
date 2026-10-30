using UnityEngine;

/// <summary>
/// カウントダウンが終わってゲームが始まる瞬間に、今のステージの曲を鳴らし始めて、BeatClock も同時に数え始めさせる担当(ゲームのシーンに置く)。
/// 曲は、今のステージの songId(stages.json)から SongCatalog で探す。songId が空・見つからないときは、Default Song を使う。
/// 鳴らすのは AudioManager 経由(前の画面の BGM は、AudioManager がフェードアウトして止める)。AudioManager がない(このシーンだけで試している)ときは、直接鳴らす。
/// 拍の数え方は BeatClock、曲の中身は SongData、カウントダウンの中身は GameCountdown の仕事。ここは「選んで、同時に始める」だけ。
/// </summary>
public class SongStarter : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] GameCountdown countdown;   // 空のときは、シーンが始まったらすぐ始める
    [SerializeField] BeatClock clock;
    [SerializeField] StageApplier stage;        // 今のステージの songId を読む(空なら Default Song)
    [SerializeField] SongCatalog catalog;

    [Header("メンバーシップのランクで曲を変える(任意)")]
    [SerializeField] MembershipSongSelector rankSongs;   // つなぐと、ランクに合う曲を、ステージの曲より優先する(ランクに曲がなければ、ステージの曲)

    [Header("標準の曲")]
    [SerializeField] SongData defaultSong;      // ステージに曲が決まっていないときの曲

    /// 今の曲のデータ(まだ曲を選んでいなければ null)。曲によって動く部品が、対象かどうかを見るために使う
    public SongData CurrentSong { get; private set; }

    /// 今鳴らしている曲の Wwise イベント(まだ鳴らしていなければ null)。ポーズ画面が、曲を止めるために使う
    public AK.Wwise.Event CurrentBgm { get; private set; }

    void OnEnable()
    {
        if (countdown != null) countdown.Completed += StartSong;
    }

    void Start()
    {
        // 曲は、アイコンをタップして鳴り始める前に決めて、State も先に選んでおく(鳴り始めてから選ぶと、切り替わるのが遅れる)
        SongData early = ChooseSong();
        if (early != null) ApplyState(early);

        if (countdown == null) StartSong();
    }

    void OnDisable()
    {
        if (countdown != null) countdown.Completed -= StartSong;
    }

    void OnDestroy()
    {
        if (clock != null) clock.StopClock();
    }

    // 今のステージの曲を選ぶ(なければ標準の曲)
    SongData ChooseSong()
    {
        if (rankSongs != null)
        {
            SongData ranked = rankSongs.Pick();
            if (ranked != null) return ranked;
        }

        if (stage != null && stage.Current != null && catalog != null)
        {
            SongData found = catalog.Find(stage.Current.songId);
            if (found != null) return found;
        }
        return defaultSong;
    }

    void StartSong()
    {
        SongData song = ChooseSong();
        if (song == null)
        {
            Debug.LogWarning("SongStarter: 曲が決まっていません(Default Song を入れてください)。", this);
            return;
        }

        CurrentSong = song;
        if (clock != null) clock.Configure(song.bpm, song.firstBeatSeconds);
        PlaySong(song);
        if (clock != null) clock.StartClock();
    }

    // 曲の State(Wwise)を選ぶ。空・無効なら何もしない
    void ApplyState(SongData song)
    {
        bool valid = song.bgmState != null && song.bgmState.IsValid();
        Debug.Log("[SongStarter] 曲「" + song.name + "」 State を選ぶ: " + valid, this);
        if (valid) song.bgmState.SetValue();
    }

    void PlaySong(SongData song)
    {
        if (song.bgmEvent == null || !song.bgmEvent.IsValid()) return;
        CurrentBgm = song.bgmEvent;

        // 曲の State(ステージごとの音の切り替え)は、鳴らす前に選ぶ
        ApplyState(song);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(song.bgmEvent);
            return;
        }
        song.bgmEvent.Post(gameObject);
    }
}
