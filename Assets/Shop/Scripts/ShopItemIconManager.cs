using System.Drawing;
using TMPro;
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
    [SerializeField][Header("自分自身を入れる")] private GameObject ItemIcon;
    [SerializeField][Header("売り切れの場合表示させるポップアップ")] private GameObject urikireImage;
    [SerializeField][Header("色々買えない理由表示させるポップアップ")] private Image notBuyImage;
    [SerializeField][Header("準備中スプライト")] private Sprite junbiSprite;
    [SerializeField][Header("トゥルーエンドスプライト")] private Sprite trueSprite;

    // インスペクターから表示したいアイテムのIDを設定(デバッグ機能)
    [SerializeField][Header("表示するアイテムID")] private int itemID = 1;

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
        UpdateItemIcon();


    }

    /// <summary>
    /// ショップに表示するアイテムID
    /// </summary>
    public void SetItemID(int ID)
    {
        itemID = ID;

    }

    /// <summary>
    /// ショップのアイコンの更新
    /// </summary>
    public void UpdateItemIcon()
    {
        // オブジェクトで今持っているIDのデータを取得
        itemData = ItemDatabaseCSV.Instance.GetItem(itemID);

        // 最初のアイテム画像表示を更新
        UpdateItemImage();
        // 最初のアイテム金額表示を更新
        UpdateItemePriceText();
        // アイテム購入可能かの判定
        PossibleBuyItem();
    }

    // アイテム画像の表示内容を更新するメソッド
    public void UpdateItemImage()
    {
        if (itemImageUI == null || itemData == null) return;

        // Resources/ 以下のパスからSpriteとしてロード
        Sprite itemSprite = Resources.Load<Sprite>(itemData.iconAssetsPass);

        if (itemSprite != null)
        {
            itemImageUI.color = UnityEngine.Color.white; // 画像がある場合は白色に
            itemImageUI.sprite = itemSprite;
            itemImageUI.enabled = true;
            //.preserveAspect = true;
        }
        else
        {
            Debug.Log($"画像の読み込みに失敗しました: {itemData.iconAssetsPass}");
        }
    }

    // アイテム金額テキストの表示内容を更新するメソッド
    public void UpdateItemePriceText()
    {
        if (itemPriceTextMesh != null)
        {
            // テキストをセット
            itemPriceTextMesh.text = $"{itemData.price:#,##0}";
        }
    }

    /// <summary>
    /// アイテムを購入できるか確認
    /// </summary>
    public void PossibleBuyItem()
    {
        // オブジェクトでデータを取得
        itemData = ItemDatabaseCSV.Instance.GetItem(itemID);

        Button btn = ItemIcon.GetComponent<Button>();

        // 現在のランクより購入したいアイテムが高ければ準備中にする
        if (itemData.itemRank > MembershipRankManager.Instance.CurrentMembershipRank)
        {
            if (btn != null) { btn.interactable = false; }
            if (notBuyImage != null)
            {
                notBuyImage.color = UnityEngine.Color.white;
                notBuyImage.sprite = junbiSprite;
                notBuyImage.gameObject.SetActive(true);
            }
            if (urikireImage != null) { urikireImage.SetActive(false); }
        }
        // セーブデータにエンディングがなく、トゥルーの場合
        else if (!PlayerSaveDataManager.Instance.Data.unlockedEnding.Contains(itemData.endingType) && itemData.endingType == EndingType.True)
        {
            if (btn != null) { btn.interactable = false; }
            if (notBuyImage != null)
            {
                notBuyImage.color = UnityEngine.Color.white;
                notBuyImage.sprite = trueSprite;
                notBuyImage.gameObject.SetActive(true);
            }
            if (urikireImage != null) { urikireImage.SetActive(false); }
        }
        // アイテムの購入可能数 - 所持個数が0以下の時（売り切れ）
        else if ((itemData.itemBuyCountMax - ItemDataSaveManager.Instance.GetItemCount(itemID)) <= 0)
        {
            if (btn != null) { btn.interactable = false; }
            if (notBuyImage != null)
            {
                notBuyImage.color = UnityEngine.Color.clear; // 売り切れのときはnotBuyImageは透明にする
            }
            if (urikireImage != null) { urikireImage.SetActive(true); }
        }
        // すべての条件をクリアしている場合（通常時）
        else
        {
            if (btn != null) { btn.interactable = true; }
            if (notBuyImage != null)
            {
                notBuyImage.color = UnityEngine.Color.clear;
            }
            if (urikireImage != null) { urikireImage.SetActive(false); }
        }
    }

    public void OnClickd()
    {
        // アイテム詳細欄に自分のIDを送る
        itemDisplayManager.UpdateItemID(itemID);

        // アイテム詳細欄を更新する
        itemDisplayManager.UpdateAll();

        // ポップアップを立ち上げる
        popupManager.OpenPopup();

    }
}


