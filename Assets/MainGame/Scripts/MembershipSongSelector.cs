using System;
using UnityEngine;

/// <summary>
/// メンバーシップのランク(ブロンズ・シルバー・ゴールド)に合う曲を、表から選んで返す担当(ゲームのシーンに置く)。
/// 曲を鳴らすこと(SongStarter)や、曲の中身(SongData)、ランクの決め方(MembershipRankManager)は知らない。
/// ランクを読めないとき(そのシーンだけで試している)や、そのランクの曲が表にないときは null を返す
/// (そのときは、SongStarter が、ステージの曲を使う)。
/// </summary>
public class MembershipSongSelector : MonoBehaviour
{
    [Serializable]
    public struct Entry
    {
        public MembershipRankType rank;   // ランク
        public SongData song;             // そのランクで流す曲
    }

    [Header("ランク → 曲(使わないランクは、表に入れない)")]
    [SerializeField] Entry[] songs;

    /// 今のランクに合う曲を返す。なければ null
    public SongData Pick()
    {
        if (songs == null) return null;
        if (MembershipRankManager.Instance == null) return null;
        if (PlayerSaveDataManager.Instance == null) return null;

        MembershipRankType rank = MembershipRankManager.Instance.CurrentMembershipRank;
        for (int i = 0; i < songs.Length; i++)
        {
            if (songs[i].rank != rank || songs[i].song == null) continue;

            Debug.Log("[MembershipSongSelector] ランク " + rank + " → 曲「" + songs[i].song.name + "」", this);
            return songs[i].song;
        }

        Debug.Log("[MembershipSongSelector] ランク " + rank + " の曲は表にありません(ステージの曲を使います)。", this);
        return null;
    }
}
