using UnityEngine;
using UnityEngine.UI; // Buttonを使うために必要

public class ButtonAddMinus : MonoBehaviour
{
    [SerializeField][Header("購入するアイテムのIDを持っているscript")] private ItemDisplayManager itemDisplayManager;

    private int itemID = 1;

    private Button myButton;

    void Awake()
    {
        // 自分自身（または子オブジェクト）からButtonコンポーネントを取得
        myButton = GetComponent<Button>();
        if (myButton == null)
        {
            myButton = GetComponentInChildren<Button>();
        }
    }

    void Start()
    {
        CheckButton();
    }

    private void OnEnable()
    {        
        // 画面が表示されたタイミングでも状態を更新
        CheckButton();
    }

    /// <summary>
    /// 購入制限や所持数を確認し、条件を満たしていればボタンを無効化する
    /// </summary>
    private void CheckButton()
    {
        SetItemID();

        myButton.interactable = true;

        if (myButton == null) return;

        // データベースやセーブマネージャーが読み込まれているか確認
        if (ItemDatabaseCSV.Instance == null || ItemDataSaveManager.Instance == null)
        {
            return;
        }

        // アイテムデータを取得
        ItemData itemData = ItemDatabaseCSV.Instance.GetItem(itemID);
        if (itemData == null) return;

        // 現在の所持数を取得
        int currentCount = ItemDataSaveManager.Instance.GetItemCount(itemID);

        // アイテムの最大購入数が1な場合
        if (itemData.itemBuyCountMax <= 1)
        {
            myButton.interactable = false; // ボタンを無効化
        }
        //// または、単純に購入可能数 - 所持数が0以下（売り切れ状態）の場合
        //else if ((itemData.itemBuyCountMax - currentCount) <= 0)
        //{
        //    myButton.interactable = false;
        //}
        //else
        //{
        //    myButton.interactable = true; // 購入可能な場合は有効化
        //}
    }

    public void SetItemID()
    {
        itemID = itemDisplayManager.GetItemID();
    }

}