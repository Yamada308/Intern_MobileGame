using UnityEngine;

public class itemBuyButton : MonoBehaviour
{
    // ポップアップを閉じるscript
    [SerializeField][Header("アイテムの詳細ポップアップを非表示にするscript")] private PopupManager popupManager;
    // 購入アイテム数を管理するscript
    [SerializeField][Header("購入するアイテム数を管理するscript")] private BuyItemCount buyItemCount;
    // 購入するアイテムのIDを持っているscript
    [SerializeField][Header("購入するアイテムのIDを持っているscript")] private ItemDisplayManager itemDisplayManager;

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

        // 購入するアイテムの個数を追加
        int buyCount = buyItemCount.GetBuyItemCount();

        // 購入するアイテムのIDと個数を渡す
        ItemDataSaveManager.Instance.AddItem(buyItemID, buyCount);

        // 購入数を0に戻す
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
}
