using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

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

    [SerializeField][Header("タブ切り替えボタン")] private GameObject tabButton;
    [SerializeField][Header("タブ切り替えボタンのカテゴリ")] private ButtonTab buttonTab = ButtonTab.NonCategory; // デフォルトだとカテゴリなしになる

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ゲーム始まったら
        buttonTab = ButtonTab.Dressup;
    }

    // Update is called once per frame
    void Update()
    {
        



    }

    public void UpdateButtonEvent()
    {
        switch (buttonTab)
        {
            case ButtonTab.Dressup: // 着せ替えタブの場合
                List<int> headpieceItemIDs = ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Headpiece);   // 頭のアイテムIDリスト
                List<int> clothesItemIDs = ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Clothes);       // 服のアイテムIDリスト
                List<int> pantsItemIDs = ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Pants);           // ズボンのアイテムIDリスト
                break;

            case ButtonTab.Goods:   // グッズタブの場合
                List<int> goodsItemIDs = ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Goods);   // グッズのアイテムIDリスト
                break;

            case ButtonTab.ScreenCustomization: // 画面着せ替えタブの場合
                List<int> screenCustomization = ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.ScreenCustomization);  // 画面着せ替えのアイテムIDリスト
            break;

            case ButtonTab.Membership:  // メンバーシップタブの場合

            break;

            default:

            break;
        }

            

    }

}
