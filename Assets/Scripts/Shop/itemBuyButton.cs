using UnityEngine;
using UnityEngine.UI;

public class ItemBuyButton : MonoBehaviour
{
    // ポップアップを閉じるscript
    [SerializeField][Header("アイテムの詳細ポップアップを非表示にするscript")] private PopupManager popupManager;
    // 購入アイテム数を管理するscript
    [SerializeField][Header("購入するアイテム数を管理するscript")] private BuyItemCount buyItemCount;
    // 購入するアイテムのIDを持っているscript
    [SerializeField][Header("購入するアイテムのIDを持っているscript")] private ItemDisplayManager itemDisplayManager;
    [SerializeField][Header("購入するボタン")] private GameObject buyButton;
    [SerializeField][Header("アイコン表記を管理するscript")] private ShopItemManager shopItemManager;

    // アイテムデータを格納する変数
    public ItemData itemData;

    void Start()
    {
        // 割り当て忘れがあったら自動で入れる
        if (popupManager == null)
        {
            popupManager = FindFirstObjectByType<PopupManager>();
        }
        if (buyItemCount == null)
        {
            buyItemCount = FindFirstObjectByType<BuyItemCount>();
        }
        if (itemDisplayManager == null)
        {
            itemDisplayManager = FindFirstObjectByType<ItemDisplayManager>();
        }
    }

    /// <summary>
    /// 購入ボタンを押したとき
    /// </summary>
    public void OnBuyButton()
    {
        // 購入するアイテムのIDを取得
        int buyItemID = itemDisplayManager.GetItemID();


        if (buyItemID != 0)
        {
            // 購入するアイテムのデータを取得
            itemData = ItemDatabaseCSV.Instance.GetItem(buyItemID);

            // 購入するアイテムの個数を追加
            int buyCount = buyItemCount.GetBuyItemCount();

            // アイテム購入数×アイテムの値段
            int totalPrice = itemData.price * buyCount;

            // アイテム購入数×アイテムの値段が現在所持してる金額より安ければ
            if (MoneyManager.Instance.Money > totalPrice)
            {
                // 所持金から購入した金額を引く
                MoneyManager.Instance.Spend(totalPrice);

                // 所持金表示を更新する
                MoneyText.Instance.UpdateMoneyText();

                // 購入するアイテムのIDと個数を渡す
                ItemDataSaveManager.Instance.AddItem(buyItemID, buyCount);

            }
        }

        shopItemManager.RefreshPageDisplay();

        // 購入数を1に戻す
        buyItemCount.ResetBuyItemCount();

        // ポップアップを閉じる
        popupManager.ClosePopup();
    }

    /// <summary>
    /// 購入しないボタンを押したとき
    /// </summary>
    public void OnNotBuyButton()
    {

        // 購入数を0に戻す
        buyItemCount.ResetBuyItemCount();

        // ポップアップを閉じる
        popupManager.ClosePopup();
    }

    /// <summary>
    /// アイテムが購入可能か判定して購入ボタンを無効化
    /// </summary>
    public void PossibleBuyItem()
    {
        // 購入するアイテムのIDを取得
        int buyItemID = itemDisplayManager.GetItemID();

        // 購入するアイテムのデータを取得
        ItemData itemData = ItemDatabaseCSV.Instance.GetItem(buyItemID);

        // 購入するアイテムの個数を取得
        int buyCount = buyItemCount.GetBuyItemCount();

        // 購入したいアイテムの値段×アイテムの購入数が所持金よりも高ければ購入ボタンを無効化
        if ((itemData.price * buyCount) > MoneyManager.Instance.Money)
        {
            Button btn = buyButton.GetComponent<Button>();
            if (btn != null)
            {
                btn.interactable = false;
            }
        }
        // そうじゃないなら購入ボタンを有効化
        else
        {
            Button btn = buyButton.GetComponent<Button>();
            if (btn != null)
            {
                btn.interactable = true;
            }
        }

    }
}
