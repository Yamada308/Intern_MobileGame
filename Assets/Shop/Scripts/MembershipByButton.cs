using UnityEngine;

public class MembershipByButton : MonoBehaviour
{
    // ポップアップを閉じるscript
    [SerializeField][Header("メンバーシップ購入ポップアップを非表示にするscript")] private PopupManager popupManager;
    [SerializeField][Header("メンバーシップランクタイプを表示するscript")] private MembershipRankDisplay membershipRankDisplay;
    [SerializeField][Header("メンバーシップボタンを管理するscript")] private MembershipButtonFunction membershipButton;

    MembershipRankType membershipRankType;

    void Start()
    {
        
    }

    /// <summary>
    /// メンバーシップ購入時にどのランクのボタンかを渡す
    /// </summary>
    /// <param name="rankType"></param>
   public void SetMembershipRankType(MembershipRankType rankType)
    {
        membershipRankType = rankType;
    }

    /// <summary>
    /// 購入ボタンを押したとき
    /// </summary>
    public void OnBuyButton()
    {
        // メンバーシップランクを更新
        MembershipRankManager.Instance.SetRankType(membershipRankType);

        // 画面上部のメンバーシップ表示を更新
        membershipRankDisplay.UpdateMembershipRank();

        // メンバーシップボタンを更新
        membershipButton.UpdateMembershipButton();


        // ポップアップを閉じる
        popupManager.ClosePopup();
    }

    /// <summary>
    /// 購入しないボタンを押したとき
    /// </summary>
    public void OnNotBuyButton()
    {

        

        // ポップアップを閉じる
        popupManager.ClosePopup();
    }
}
