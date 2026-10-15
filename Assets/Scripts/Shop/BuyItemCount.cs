using NUnit.Framework.Interfaces;
using TMPro;
using UnityEngine;

public class BuyItemCount : MonoBehaviour
{

    // インスペクターからアイテムの購入数を表示したいTextMeshProを割り当てる枠
    [SerializeField][Header("アイテムの購入数を表示するテキスト")] private TextMeshProUGUI buyItemTextMesh;

    private int buyItemCount = 1;

    void Start()
    {
        // 最初に購入数をゼロにする
        UpdateBuyItemText();
    }

    /// <summary>
    /// アイテム購入数を増やす(上限99)
    /// </summary>
    public void AddBuyItemCount()
    {
        // 購入数を増やす
        ++buyItemCount;

        // 購入数が99以上なら99にする
        if (buyItemCount >= 99)
        {
            buyItemCount = 99;
        }

        // テキストを更新する
        UpdateBuyItemText();
    }

    /// <summary>
    /// アイテム購入数を減らす(下限0)
    /// </summary>
    public void MinusBuyItemCount()
    {
        // 購入数を減らす
        --buyItemCount;

        // 購入数が0以下なら0にする
        if (buyItemCount <= 0)
        {
            buyItemCount = 0;
        }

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
    /// 購入数を0に戻す
    /// </summary>
    public void ResetBuyItemCount()
    {
        // 購入数をリセット
        buyItemCount = 1;

        // 0が表示されるように表示内容を更新
        UpdateBuyItemText();
    }
}
