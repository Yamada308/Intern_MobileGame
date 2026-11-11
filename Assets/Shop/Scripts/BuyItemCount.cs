using System.Collections;
using TMPro;
using UnityEngine;

public class BuyItemCount : MonoBehaviour
{
    // インスペクターからアイテムの購入数を表示したいTextMeshProを割り当てる枠
    [SerializeField][Header("アイテムの購入数を表示するテキスト")] private TextMeshProUGUI buyItemTextMesh;
    [SerializeField][Header("購入するアイテムのIDを持っているscript")] private ItemDisplayManager itemDisplayManager;
    [SerializeField][Header("購入ボタンが押せるかのscript")] private ItemBuyButton itemBuyButton;

    [SerializeField][Header("長押しと判定されるまでの待ち時間（秒）")] private float autoRepeatDelay = 0.3f; // 
    [SerializeField][Header("長押し中の増減スピード（秒）")] private float autoRepeatRate = 0.001f;  // 

    [SerializeField] private PlaySE addPlaySE;
    [SerializeField] private PlaySE minusPlaySE;

    // 長押し判定のためのタイマーと状態管理
    private float addTimer = 0.0f;
    private float minusTimer = 0.0f;
    private bool isPressingAdd = false;
    private bool isPressingMinus = false;

    private int buyItemCount = 1;

    void Start()
    {
        // 最初に購入数を設定してテキストを更新
        UpdateBuyItemText();
    }

    void Update()
    {
        // 長押しによる連続増減のタイマー処理
        HandleLongPress();
    }

    /// <summary>
    /// 長押しによる連続増減を管理する関数
    /// </summary>
    private void HandleLongPress()
    {
        // プラスボタン長押し中
        if (isPressingAdd)
        {
            addTimer += Time.deltaTime;
            if (addTimer >= autoRepeatDelay)
            {
                AddBuyItemCount();
                addPlaySE.Play();
                addTimer = 0.0f;
                addTimer -= autoRepeatRate - autoRepeatDelay; // 次の移動までの間隔を作る
            }
        }

        // マイナスボタン長押し中
        if (isPressingMinus)
        {
            minusTimer += Time.deltaTime;
            if (minusTimer >= autoRepeatDelay)
            {
                MinusBuyItemCount();
                minusPlaySE.Play();
                minusTimer = 0.0f;
                minusTimer -= autoRepeatRate - autoRepeatDelay; // 次の移動までの間隔を作る
            }
        }
    }

    /// <summary>
    /// アイテム購入数を増やす
    /// </summary>
    public void AddBuyItemCount()
    {
        // 購入するアイテムのIDを取得
        int buyItemID = itemDisplayManager.GetItemID();

        // 購入するアイテムのデータを取得
        ItemData itemData = ItemDatabaseCSV.Instance.GetItem(buyItemID);

        int buymax = itemData.itemBuyCountMax - ItemDataSaveManager.Instance.GetItemCount(buyItemID);

        // 購入数を増やす
        ++buyItemCount;

        // 購入数が上限以上なら上限にする
        if (buyItemCount >= buymax)
        {
            buyItemCount = buymax;
        }
        // 購入数が1以下なら1にする
        if (buyItemCount <= 1)
        {
            buyItemCount = 1;
        }

        // 購入ボタンが押せるかの判定
        itemBuyButton.PossibleBuyItem();

        // テキストを更新する
        UpdateBuyItemText();
    }

    /// <summary>
    /// アイテム購入数を減らす
    /// </summary>
    public void MinusBuyItemCount()
    {
        // 購入するアイテムのIDを取得
        int buyItemID = itemDisplayManager.GetItemID();

        // 購入するアイテムのデータを取得
        ItemData itemData = ItemDatabaseCSV.Instance.GetItem(buyItemID);

        int buymax = itemData.itemBuyCountMax - ItemDataSaveManager.Instance.GetItemCount(buyItemID);

        // 購入数を減らす
        --buyItemCount;

        // 購入数が上限以上なら上限にする
        if (buyItemCount >= buymax)
        {
            buyItemCount = buymax;
        }
        // 購入数が1以下なら1にする
        if (buyItemCount <= 1)
        {
            buyItemCount = 1;
        }

        // 購入ボタンが押せるかの判定
        itemBuyButton.PossibleBuyItem();

        // テキストを更新する
        UpdateBuyItemText();
    }

    /// <summary>
    /// アイテム購入数テキストの表示内容を更新するメソッド
    /// </summary>
    public void UpdateBuyItemText()
    {
        // テキストをセット
        buyItemTextMesh.text = $"{buyItemCount}個";
    }

    /// <summary>
    /// 現在の購入数を取得
    /// </summary>
    public int GetBuyItemCount()
    {
        return buyItemCount;
    }

    /// <summary>
    /// 購入数を1に戻す
    /// </summary>
    public void ResetBuyItemCount()
    {
        // 購入数をリセット
        buyItemCount = 1;

        // 表示内容を更新
        UpdateBuyItemText();
    }

    public void PushAddStart()
    {
        isPressingAdd = true;
        addTimer = 0.0f;
        AddBuyItemCount(); // 押した瞬間に1回増やす
    }

    public void PushAddEnd()
    {
        isPressingAdd = false;
    }

    public void PushMinusStart()
    {
        isPressingMinus = true;
        minusTimer = 0.0f;
        MinusBuyItemCount(); // 押した瞬間に1回減らす
    }

    public void PushMinusEnd()
    {
        isPressingMinus = false;
    }
}