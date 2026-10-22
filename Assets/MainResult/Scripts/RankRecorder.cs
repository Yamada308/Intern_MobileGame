using UnityEngine;

/// <summary>
/// 今回のプレイのランクを、共通のセーブデータ(PlayerSaveData.lastRank)に書き込んで保存する担当(リザルトのシーンに置く)。
/// ランクの計算は RankOutcome のもの(RankView と同じ結果)を使う。表示や、エンディングの判定は知らない。
/// エンディングなど、ほかの場面は、PlayerSaveDataManager.Instance.Data.lastRank を読むだけでよい。
/// PlayerSaveDataManager がシーンにないとき(Title を通らずに試したとき)は、警告だけ出して何もしない。
/// </summary>
public class RankRecorder : MonoBehaviour
{
    void Start()
    {
        PlayerSaveDataManager save = PlayerSaveDataManager.Instance;
        if (save == null || save.Data == null)
        {
            Debug.LogWarning("RankRecorder: PlayerSaveDataManager がないので、ランクを保存できません(Title から通しで再生してください)。", this);
            return;
        }

        RankOutcome outcome = RankOutcome.Create();
        save.Data.lastRank = outcome.Rank;
        save.Save();
    }
}
