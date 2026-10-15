using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public enum MembershipRankType
{
    NotRank,    // ランク無し
    LowRank,    // 低ランク
    NormalRank, // 普通ランク
    HighRank    // 高ランク
}

public class MembershipRank : MonoBehaviour
{
    //外部からアクセスできるようにするためのシングルトンインスタンス
    public static MembershipRank Instance { get; private set; }

    // インスペクターからランクカラーイメージを表示したいImageを割り当てる枠
    [SerializeField][Header("メンバーシップランクの画像を表示するイメージ")] private Image rankImageUI;

    [Header("色の設定")]
    [SerializeField][Header("ランク無しのイメージカラー")] private Color notRankColor = new Color(120f / 255f, 120f / 255f, 120f / 255f, 1f);
    [SerializeField][Header("低ランクのイメージカラー")] private Color lowRankColor = new Color(255f / 255f, 242f / 255f, 86f / 255f, 1f);
    [SerializeField][Header("普通ランクのイメージカラー")] private Color normalRankColor = new Color(172f / 255f, 255f / 255f, 86f / 255f, 1f);
    [SerializeField][Header("高ランクのイメージカラー")] private Color highRankColor = new Color(86f / 255f, 255f / 255f, 218f / 255f, 1f);

    private MembershipRankType currentRankType = MembershipRankType.NotRank;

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

    void Start()
    {
        UpdateMembershipRank();
    }

    /// <summary>
    /// 現在のランクタイプを更新
    /// </summary>
    /// <param name="rankType">新しいランクタイプ</param>
    public void SetRankType(MembershipRankType rankType)
    {
        currentRankType = rankType;
    }

    /// <summary>
    /// 現在のランクタイプの取得
    /// </summary>
    /// <returns></returns>
    public MembershipRankType GetRankType()
    {
        return currentRankType;
    }

    /// <summary>
    /// ショップ画面上部の表示を更新する
    /// </summary>
    public void UpdateMembershipRank()
    {
        switch (currentRankType)
        {
            case MembershipRankType.NotRank:
                // ドットの色を更新
                rankImageUI.color = notRankColor;
                break;

            case MembershipRankType.LowRank:
                rankImageUI.color = lowRankColor;
                break;

            case MembershipRankType.NormalRank:
                rankImageUI.color = normalRankColor;
                break;

            case MembershipRankType.HighRank:
                rankImageUI.color = highRankColor;
                break;

        }
    }
}
