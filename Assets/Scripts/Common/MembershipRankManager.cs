using System;
using UnityEngine;


public enum MembershipRankType
{
    NotRank,    // ランク無し
    BronzeRank,    // 低ランク
    SilverRank, // 普通ランク
    GoldRank,    // 高ランク
}

public class MembershipRankManager : MonoBehaviour
{
    //外部からアクセスできるようにするためのシングルトンインスタンス
    public static MembershipRankManager Instance { get; private set; }

    /// <summary>
    /// メンバーシップランクが変更されたときに発行されるイベント
    /// 引数は現在のメンバーシップランク
    /// </summary>
    public event Action<int> OnMembershipRankChanged;


    /// <summary>
    /// 外部からの現在のメンバーシップランクを取得するためのプロパティ
    /// </summary>
    public MembershipRankType CurrentMembershipRank => PlayerSaveDataManager.Instance.Data.membershipRank;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        //シングルトンインスタンスを設定
        Instance = this;

        // 破棄されないようにする
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// 現在のランクタイプを更新
    /// </summary>
    /// <param name="rankType">新しいランクタイプ</param>
    public void SetRankType(MembershipRankType rankType)
    {
        PlayerSaveDataManager.Instance.Data.membershipRank = rankType;

        Changed();
    }

    /// <summary>
    /// メンバーシップランクが変更されたときに呼ばれるメソッド
    /// </summary>
    void Changed()
    {
        //イベントに登録しているリスナーへ新しいメンバーシップランクを通知する
        OnMembershipRankChanged?.Invoke((int)CurrentMembershipRank);

        //データを保存する
        PlayerSaveDataManager.Instance.Save();
    }


}
