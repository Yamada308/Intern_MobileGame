using TMPro;
using UnityEngine;
using UnityEngine.UI; // Imageを使用するために必要

public class ItemDisplayManager : MonoBehaviour
{
    // インスペクターからアイテム名を表示したいTextMeshProを割り当てる枠
    [SerializeField][Header("アイテムの名前を表示するテキスト")] private TextMeshProUGUI itemNameTextMesh;
    // インスペクターからアイテム画像を表示したいImageを割り当てる枠
    [SerializeField][Header("アイテムの画像を表示するイメージ")] private Image itemImageUI;
    // インスペクターからアイテム説明を表示したいTextMeshProを割り当てる枠
    [SerializeField][Header("アイテムの説明を表示するテキスト")] private TextMeshProUGUI itemExplanationTextMesh;
    [SerializeField][Header("アイテムが購入可能か判定するscript")] private ItemBuyButton itemBuyButton;

    // インスペクターから表示したいアイテムのIDを設定(デバッグ機能)
    [SerializeField][Header("表示するアイテムID")] private int itemeID = 1;

    // アイテムデータを格納する変数
    public ItemData itemData;

    private void Awake()
    {
        
    }

    void Start()
    {
        UpdateAll();


    }

    /// <summary>
    /// 詳細欄の名前、画像、説明の表示を更新する
    /// </summary>
    public void UpdateAll()
    {
        // オブジェクトで詳細欄に表示させるアイテムのデータを取得
        itemData = ItemDatabaseCSV.Instance.GetItem(itemeID);

        // 最初のアイテム名表示を更新
        UpdateItemeNameText();
        // 最初のアイテム画像表示を更新
        UpdateItemImage();
        // 最初のアイテム説明表示を更新
        UpdateItemeExplanationText();

        // アイテムが購入可能か判定
        itemBuyButton.PossibleBuyItem();
    }

    // アイテム名テキストの表示内容を更新するメソッド
    public void UpdateItemeNameText()
    {
        if (itemNameTextMesh != null)
        {
            // テキストをセット
            itemNameTextMesh.text = $"{itemData.name}";
        }
    }

    // アイテム説明テキストの表示内容を更新するメソッド
    public void UpdateItemeExplanationText()
    {
        if (itemExplanationTextMesh != null)
        {
            // テキストをセット
            itemExplanationTextMesh.text = $"{itemData.explanation}";
        }
    }

    // アイテム画像の表示内容を更新するメソッド
    public void UpdateItemImage()
    {
        if (itemImageUI == null || itemData == null) return;

        // Resources/ 以下のパスからSpriteとしてロード
        Sprite itemSprite = Resources.Load<Sprite>(itemData.iconAssetsPass);

        if (itemSprite != null)
        {
            itemImageUI.color = Color.white; // 画像がある場合は白色に
            itemImageUI.sprite = itemSprite;
            itemImageUI.enabled = true;
            //.preserveAspect = true;
        }
        else
        {
            Debug.LogError($"画像の読み込みに失敗しました: {itemData.iconAssetsPass}");
        }
    }

    /// <summary>
    /// 詳細欄に表示させるアイテムのIDを更新する
    /// </summary>
    public void UpdateItemID(int ID)
    {
        itemeID = ID;
    }

    /// <summary>
    /// 詳細欄に表示さているアイテムのIDを渡す
    /// </summary>
    public int GetItemID()
    {
        return itemeID;
    }
}
