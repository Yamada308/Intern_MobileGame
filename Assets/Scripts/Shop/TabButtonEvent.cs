using System.Collections.Generic;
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
        
    }

    // Update is called once per frame
    void Update()
    {
        



    }

    public void UpdateButtonEvent()
    {
        List<int> dressupItemIDs = new List<int>();   // ドレスアップタグの場合服飾系をまとめるリスト

        switch (buttonTab)
        {
            case ButtonTab.Dressup: // 着せ替えタブの場合
                dressupItemIDs.AddRange(ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Headpiece));   // 頭のアイテムIDリストを追加
                dressupItemIDs.AddRange(ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Clothes));     // 服のアイテムIDリストを追加
                dressupItemIDs.AddRange(ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Pants));       // ズボンのアイテムIDリストを追加
                ShopManager.Instance.SelectTab(dressupItemIDs);
                Debug.Log($"Dressupタブに変更しました");
                break;

            case ButtonTab.Goods:   // グッズタブの場合
                List<int> goodsItemIDs = ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Goods);   // グッズのアイテムIDリスト
                ShopManager.Instance.SelectTab(goodsItemIDs);
                Debug.Log($"Goodsタブに変更しました");
                break;

            case ButtonTab.ScreenCustomization: // 画面着せ替えタブの場合
                List<int> screenCustomizationIDs = ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.ScreenCustomization);  // 画面着せ替えのアイテムIDリスト
                ShopManager.Instance.SelectTab(screenCustomizationIDs);
                Debug.Log($"ScreenCustomizationタブに変更しました");
                break;

            case ButtonTab.Membership:  // メンバーシップタブの場合

            break;

            default:

            break;
        }

            

    }

}
