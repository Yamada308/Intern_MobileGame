using UnityEngine;

/// <summary>
/// 曲1つ分の設定(Project ウィンドウで右クリック → Create → Game → Song Data)。
/// 曲を足すときは、これを1つ作って、SongCatalog に登録するだけ。コードもシーンも触らない。
/// ・Id         : stages.json の songId と同じ名前(重複しない名前)
/// ・Bgm Event  : Wwise の BGM のイベント(例: Play_Music_InGame)
/// ・Bpm        : 曲のテンポ(Wwise の Music Segment の Tempo と同じ値)
/// ・Bgm State  : Wwise の State(例: InGame_State の Stage1)。曲を鳴らす前に、これを選ぶ。空なら選ばない
///                 (InGame の曲は、State が合う音だけが鳴る。選ばないと、None のままで無音になる)
/// ・First Beat Seconds : 曲の頭から、最初の拍までの秒数(曲の頭が拍の頭なら 0)
/// </summary>
[CreateAssetMenu(menuName = "Game/Song Data")]
public class SongData : ScriptableObject
{
    public string id = "";
    public string displayName = "";
    public AK.Wwise.Event bgmEvent;
    public AK.Wwise.State bgmState;
    public float bpm = 120f;
    public float firstBeatSeconds = 0f;
}
