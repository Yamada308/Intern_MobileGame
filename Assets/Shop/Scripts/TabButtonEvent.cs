using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TabButtonEvent : MonoBehaviour
{
    public enum ButtonTab
    {
        Dressup,        // 着せ替え
        Goods,          // グッズ
        ScreenCustomization,    // 画面着せ替え
        Membership,     // メンバーシップ
        NonCategory,    // カテゴリなし
    }

    [SerializeField][Header("タブ切り替えボタン(自分)")] private GameObject tabButton;
    [SerializeField][Header("タブ切り替えボタンのリスト")] private List<TabButtonEvent> tabButtonList;
    [SerializeField][Header("タブ切り替えボタンのカテゴリ")] private ButtonTab buttonTab = ButtonTab.NonCategory; // デフォルトだとカテゴリなしになる
    [SerializeField][Header("タブ非セレクト状態のスプライト")] private Sprite selectSprite;
    [SerializeField][Header("タブセレクト状態のスプライト")] private Sprite notSelectSprite;

    [SerializeField][Header("メンバーシップ表示切替のscript")] private MembershipTab membershipTab;

    private Image targetImage; // 自分自身のイメージを入れる変数

    private void Awake()
    {
        // 起動時に自分についているイメージコンポーネントを取得する
        if (tabButton != null)
        {
            targetImage = tabButton.GetComponent<Image>();
        }

    }

    

    public void UpdateButtonEvent()
    {

        
        // すべてのタブの見た目を「非選択」に戻し、ボタンを有効化する
        foreach (var tab in tabButtonList)
        {
            if (tab != null)
            {
                tab.SetTabState(false);
            }
        }

        // 自分自身を「選択中」の状態にする
        SetTabState(true);

        List<int> dressupItemIDs = new List<int>();   // ドレスアップタグの場合服飾系をまとめるリスト

        switch (buttonTab)
        {
            

            case ButtonTab.Goods:   // グッズタブの場合
                membershipTab.ChangeMembershipTab(true);
                List<int> goodsItemIDs = ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Goods);   // グッズのアイテムIDリスト
                ShopItemManager.Instance.SelectTab(goodsItemIDs);
                break;

            case ButtonTab.Dressup:
                membershipTab.ChangeMembershipTab(true);
                dressupItemIDs.AddRange(ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Headpiece));   // 頭のアイテムIDリストを追加
                dressupItemIDs.AddRange(ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Clothes));     // 服のアイテムIDリストを追加
                dressupItemIDs.AddRange(ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Pants));       // ズボンのアイテムIDリストを追加
                ShopItemManager.Instance.SelectTab(dressupItemIDs);
                break;

            case ButtonTab.ScreenCustomization: // 画面着せ替えタブの場合
                membershipTab.ChangeMembershipTab(true);
                List<int> screenCustomizationIDs = ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.ScreenCustomization);  // 画面着せ替えのアイテムIDリスト
                ShopItemManager.Instance.SelectTab(screenCustomizationIDs);
                break;

            case ButtonTab.Membership:  // メンバーシップタブの場合
                membershipTab.ChangeMembershipTab(false);
            break;

            default:

            break;
        }

            

    }

    /// <summary>
    /// タブの選択・非選択の状態を切り替える共通メソッド
    /// </summary>
    /// <param name="isSelected">trueなら選択中、falseなら非選択</param>
    public void SetTabState(bool isSelected)
    {
        // 選択中かどうかに応じて、スプライトを直接切り替える
        if (targetImage != null)
        {
            targetImage.sprite = isSelected ? notSelectSprite : selectSprite;
        }

        // 選択中のタブは連打できないようにボタン自体を無効化する
        Button btn = tabButton.GetComponent<Button>();
        if (btn != null)
        {
            btn.interactable = !isSelected;
        }
    }

}
