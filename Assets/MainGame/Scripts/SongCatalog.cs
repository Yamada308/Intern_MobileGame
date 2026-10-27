using UnityEngine;

/// <summary>
/// 曲(SongData)の一覧を持って、ID から探す担当(ゲームのシーンに置く)。
/// どの曲を使うか(stages.json の songId)や、鳴らすこと(SongStarter)は知らない。
/// </summary>
public class SongCatalog : MonoBehaviour
{
    [SerializeField] SongData[] songs;

    /// ID の曲を返す。見つからなければ null
    public SongData Find(string id)
    {
        if (songs == null || string.IsNullOrEmpty(id)) return null;

        for (int i = 0; i < songs.Length; i++)
        {
            if (songs[i] == null) continue;
            if (songs[i].id == id) return songs[i];
        }
        return null;
    }
}
