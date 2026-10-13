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

    // インスペクターから表示したいアイテムのIDを設定(デバッグ機能)
    [SerializeField][Header("表示するアイテムID")] private int itemeID = 1;

    // アイテムデータを格納する変数
    public ItemData itemData;

    private void Awake()
    {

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
}


