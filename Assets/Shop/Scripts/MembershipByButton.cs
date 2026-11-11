using UnityEngine;
using UnityEngine.UI;

public class MembershipByButton : MonoBehaviour
{
    // ポップアップを閉じるscript
    [SerializeField][Header("メンバーシップ購入ポップアップを非表示にするscript")] private PopupManager popupManager;
    [SerializeField][Header("メンバーシップランクタイプを表示するscript")] private MembershipRankDisplay membershipRankDisplay;
    [SerializeField][Header("メンバーシップボタンを管理するscript")] private MembershipButtonFunction membershipButton;

    [SerializeField][Header("ブロンズメンバーシップ値段")] private int bronzePrice = 10000;
    [SerializeField][Header("シルバーメンバーシップ値段")] private int silverPrice = 30000;
    [SerializeField][Header("ゴールドメンバーシップ値段")] private int goldPrice = 100000;

    [SerializeField][Header("購入ボタン")] private GameObject buyButton;

    MembershipRankType membershipRankType;

    private int price = 0;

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

        switch (membershipRankType)
        {
            case MembershipRankType.BronzeRank:
                price = bronzePrice;
                break;
            case MembershipRankType.SilverRank:
                price = silverPrice;
                break;
            case MembershipRankType.GoldRank:
                price = goldPrice;
                break;
            default:
                return;
        }

        SetActiveBuyButton();
    }

    /// <summary>
    /// 購入ボタンが押せるか押せないかの切り替え
    /// </summary>
    public void SetActiveBuyButton()
    {
        Button btn = buyButton.GetComponent<Button>();

        if (price > MoneyManager.Instance.Money)
        {
            btn.interactable = false;
        }
        else
        {
            btn.interactable = true;
        }
    }

    /// <summary>
    /// 購入ボタンを押したとき
    /// </summary>
    public void OnBuyButton()
    {
        // 所持金チェック
        if (price > MoneyManager.Instance.Money)
        {
            return;
        }

        // お金を減らす共通処理
        MoneyManager.Instance.Spend(price);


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
