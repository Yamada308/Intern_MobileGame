using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemIconManager : MonoBehaviour
{
    // インスペクターからアイテム画像を表示したいImageを割り当てる枠
    [SerializeField][Header("アイテムの画像を表示するイメージ")] private Image itemImageUI;
    // インスペクターからアイテムの値段を表示したいTextMeshProを割り当てる枠
    [SerializeField][Header("アイテムの金額を表示するテキスト")] private TextMeshProUGUI itemPriceTextMesh;
    // ポップアップ時に表示させるディスプレイを割り当てる
    [SerializeField][Header("アイテムの詳細欄を表示するディスプレイ")] private ItemDisplayManager itemDisplayManager;
    // ポップアップさせるscript
    [SerializeField][Header("アイテムの詳細ポップアップを表示するscript")] private PopupManager popupManager;

    // インスペクターから表示したいアイテムのIDを設定(デバッグ機能)
    [SerializeField][Header("表示するアイテムID")] private int itemeID = 1;

    // アイテムデータを格納する変数
    public ItemData itemData;

    private void Awake()
    {
        // 割り当て忘れがあったら自動で入れる
        if (itemDisplayManager == null)
        {
            itemDisplayManager = FindFirstObjectByType<ItemDisplayManager>();
        }
        if (popupManager == null)
        {
            popupManager = FindFirstObjectByType<PopupManager>();
        }
    }

    void Start()
    {
        // オブジェクトで初期シーンのデータを取得
        itemData = ItemDatabaseCSV.Instance.GetItem(itemeID);

        
        // 最初のアイテム画像表示を更新
        UpdateItemImage();
        // 最初のアイテム金額表示を更新
        UpdateItemePriceText();

    }

    /// <summary>
    /// ショップに表示するアイテムID
    /// </summary>
    public void SetItemID(int ID)
    {
        itemeID = ID;

    }

    /// <summary>
    /// ショップのアイコンの更新
    /// </summary>
    public void UpdateItemIcon()
    {
        // オブジェクトで今持っているIDのデータを取得
        itemData = ItemDatabaseCSV.Instance.GetItem(itemeID);

        UpdateItemImage();
        UpdateItemePriceText();
    }

    // アイテム画像の表示内容を更新するメソッド
    public void UpdateItemImage()
    {
        if (itemImageUI == null || itemData == null) return;

        // Resources/ 以下のパスからSpriteとしてロード
        Sprite itemSprite = Resources.Load<Sprite>(itemData.assetsPass);

        if (itemSprite != null)
        {
            itemImageUI.color = Color.white; // 画像がある場合は白色に
            itemImageUI.sprite = itemSprite;
            itemImageUI.enabled = true;
            //.preserveAspect = true;
        }
        else
        {
            Debug.Log($"画像の読み込みに失敗しました: {itemData.assetsPass}");
        }
    }

    // アイテム金額テキストの表示内容を更新するメソッド
    public void UpdateItemePriceText()
    {
        if (itemPriceTextMesh != null)
        {
            // テキストをセット
            itemPriceTextMesh.text = $"{itemData.price:#,##0}円";
        }
    }

    public void OnClickd()
    {
        // アイテム詳細欄に自分のIDを送る
        itemDisplayManager.UpdateItemID(itemeID);

        // アイテム詳細欄を更新する
        itemDisplayManager.UpdateDetailAll();

        // ポップアップを立ち上げる
        popupManager.OpenPopup();

    }
}


