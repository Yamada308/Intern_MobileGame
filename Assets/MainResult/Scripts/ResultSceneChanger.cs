using UnityEngine;

/// <summary>
/// ボタンの OnClick から呼んで、傘の遷移でシーンを移る担当。どの画面でも使える。
/// Fade には頼らないので、Fade のプレハブがないシーンでも動く。
/// 遷移中の連打は無視する。いつ呼ぶか・どの見た目のボタンかは知らない。
/// </summary>
public class ResultSceneChanger : MonoBehaviour
{
    /// 指定したシーンへ、傘の遷移で移る
    public void Go()
    {
        // メンバーシップランクがゴールドの場合
        if (PlayerSaveDataManager.Instance.Data.membershipRank == MembershipRankType.GoldRank)
        {
            // エンディングに飛ぶ
            if (SceneTransition.IsBusy) return;
            SceneTransition.Go("EndingScene");
        }
        else
        {
            // ゴールドになってない場合ホームに戻る
            if (SceneTransition.IsBusy) return;
            SceneTransition.Go("HomeScene");
        }

    }
}
