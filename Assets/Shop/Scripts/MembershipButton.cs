using UnityEngine;

public class MembershipButton : MonoBehaviour
{
    // ポップアップを開くscript
    [SerializeField][Header("メンバーシップ購入ポップアップを表示するscript")] private PopupManager popupManager;
    [SerializeField][Header("メンバーシップ購入ボタンscript")] private MembershipByButton membershipByButton;
    [SerializeField][Header("ボタンのメンバーシップランク")] private MembershipRankType membershipRankType;

    /// <summary>
    /// メンバーシップボタンを押したとき
    /// </summary>
    public void OnMembershipButton()
    {
        membershipByButton.SetMembershipRankType(membershipRankType);



        // ポップアップを開く
        popupManager.OpenPopup();
    }

}
