using UnityEngine;

public class MembershipByButton : MonoBehaviour
{
    // ポップアップを閉じるscript
    [SerializeField][Header("メンバーシップ購入ポップアップを非表示にするscript")] private PopupManager popupManager;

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
        MembershipRank.Instance.SetRankType(membershipRankType);

        // 画面上部のメンバーシップ表示を更新
        MembershipRank.Instance.UpdateMembershipRank();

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
