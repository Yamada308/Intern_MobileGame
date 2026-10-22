using UnityEngine;
using UnityEngine.UI;


public class MembershipRankDisplay : MonoBehaviour
{

    // インスペクターからランクカラーイメージを表示したいImageを割り当てる枠
    [SerializeField][Header("メンバーシップランクのアイコン画像を表示するイメージ")] private Image rankIconImageUI;
    [SerializeField][Header("メンバーシップランクのランク名画像を表示するイメージ")] private Image rankNameImageUI;

    [SerializeField][Header("メンバーシップランクのランクアイコン画像のスプライト(ランク無し)")] private Sprite nonIconSprite;
    [SerializeField][Header("メンバーシップランクのランクアイコン画像のスプライト(ブロンズ)")] private Sprite bronzeIconSprite;
    [SerializeField][Header("メンバーシップランクのランクアイコン画像のスプライト(シルバー)")] private Sprite silverIconSprite;
    [SerializeField][Header("メンバーシップランクのランクアイコン画像のスプライト(ゴールド)")] private Sprite goldIconSprite;

    [SerializeField][Header("メンバーシップランクのランク名前画像のスプライト(ブロンズ)")] private Sprite bronzeNameSprite;
    [SerializeField][Header("メンバーシップランクのランク名前画像のスプライト(シルバー)")] private Sprite silverNameSprite;
    [SerializeField][Header("メンバーシップランクのランク名前画像のスプライト(ゴールド)")] private Sprite goldNameSprite;



    [Header("色の設定")]
    [SerializeField][Header("ランク無しのイメージカラー")] private Color notRankColor = new Color(120f / 255f, 120f / 255f, 120f / 255f, 1f);

    private MembershipRankType currentRankType = MembershipRankType.NotRank;

    private void Awake()
    {
        
    }

    void Start()
    {
        UpdateMembershipRank();
    }


    /// <summary>
    /// ショップ画面上部の表示を更新する
    /// </summary>
    public void UpdateMembershipRank()
    {
        currentRankType = MembershipRankManager.Instance.CurrentMembershipRank;

        switch (currentRankType)
        {
            case MembershipRankType.NotRank:
                // ドットの色を更新
                rankIconImageUI.sprite = nonIconSprite;
                rankIconImageUI.color = notRankColor;
                rankNameImageUI.color = Color.clear;
                break;

            case MembershipRankType.BronzeRank:
                rankIconImageUI.color = Color.white;
                rankIconImageUI.sprite = bronzeIconSprite;
                rankNameImageUI.color = Color.white;
                rankNameImageUI.sprite = bronzeNameSprite;
                MembershipRankManager.Instance.SetRankType(currentRankType);
                break;

            case MembershipRankType.SilverRank:
                rankIconImageUI.color = Color.white;
                rankIconImageUI.sprite = silverIconSprite;
                rankNameImageUI.color = Color.white;
                rankNameImageUI.sprite = silverNameSprite;
                MembershipRankManager.Instance.SetRankType(currentRankType);
                break;

            case MembershipRankType.GoldRank:
                rankIconImageUI.color = Color.white;
                rankIconImageUI.sprite = goldIconSprite;
                rankNameImageUI.color = Color.white;
                rankNameImageUI.sprite = goldNameSprite;
                MembershipRankManager.Instance.SetRankType(currentRankType);
                break;

        }
    }
}
