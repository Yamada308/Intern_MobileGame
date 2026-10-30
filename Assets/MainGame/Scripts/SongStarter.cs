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

    [Header("標準の曲")]
    [SerializeField] SongData defaultSong;      // ステージに曲が決まっていないときの曲

    /// 今鳴らしている曲の Wwise イベント(まだ鳴らしていなければ null)。ポーズ画面が、曲を止めるために使う
    public AK.Wwise.Event CurrentBgm { get; private set; }

    void OnEnable()
    {
        if (countdown != null) countdown.Completed += StartSong;
    }

    void Start()
    {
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

        if (clock != null) clock.Configure(song.bpm, song.firstBeatSeconds);
        PlaySong(song);
        if (clock != null) clock.StartClock();
    }

    void PlaySong(SongData song)
    {
        if (song.bgmEvent == null || !song.bgmEvent.IsValid()) return;
        CurrentBgm = song.bgmEvent;

        // 曲の State(ステージごとの音の切り替え)は、鳴らす前に選ぶ
        if (song.bgmState != null && song.bgmState.IsValid()) song.bgmState.SetValue();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(song.bgmEvent);
            return;
        }
        song.bgmEvent.Post(gameObject);
    }
}
