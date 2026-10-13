using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI; // Imageを使用するために必要

public class PageCountManager : MonoBehaviour
{
    // インスペクターからページ数を表示したいTextMeshProを割り当てる枠
    [SerializeField][Header("ページ数を表示するテキスト")] private TextMeshProUGUI itemNameTextMesh;
    // インスペクターからページイメージを表示したいImageを割り当てる枠
    [SerializeField][Header("ページ数カウントの画像を表示するイメージ")] private List<Image> itemImageUI;

    [Header("色の設定")]
    [SerializeField][Header("選択中ページのイメージカラー")] private Color selectedColor = new Color(53f / 255f, 53f / 255f, 53f / 255f, 1f);
    [SerializeField][Header("非選択ページのイメージカラー")] private Color notSelectedColor = new Color(134f / 255f, 134f / 255f, 134f / 255f, 1f);

    private int currentPage = 1; // 現在のページ数

    void Start()
    {
        // 最初のページ数を表示
        UpdatePageIndicator(1,2);
    }

    /// <summary>
    /// ページインジケーターの表示を更新する
    /// </summary>
    /// <param name="currentPage">現在のページ（1始まり）</param>
    /// <param name="totalPages">総ページ数</param>
    public void UpdatePageIndicator(int currentPage, int totalPages)
    {
        // 1. 各ドットの色を更新
        for (int i = 0; i < itemImageUI.Count; i++)
        {
            // 総ページ数を超えるドットは非表示にする
            if (i >= totalPages)
            {
                itemImageUI[i].gameObject.SetActive(false);
                continue;
            }

            itemImageUI[i].gameObject.SetActive(true);

            // インデックスと現在のページを比較して色を切り替え
            if (i == currentPage - 1)
            {
                itemImageUI[i].color = selectedColor;
            }
            else
            {
                itemImageUI[i].color = notSelectedColor;
            }
        }

        if (itemNameTextMesh != null)
        {
            // テキストをセット
            itemNameTextMesh.text = $"{currentPage}/{totalPages}";
        }


    }




}
