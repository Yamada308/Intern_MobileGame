using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI; // Imageを使用するために必要

public class PageCountManager : MonoBehaviour
{
    // インスペクターからページ数を表示したいTextMeshProを割り当てる枠
    [SerializeField][Header("ページ数を表示するテキスト")] private TextMeshProUGUI itemNameTextMesh;
    // ページ数に応じた画像を表示するためのImageコンポーネント
    [SerializeField][Header("ページ画像を表示するイメージ")] private Image pageImage;
    // インスペクターからページイメージを表示したいImageを割り当てる枠
    [SerializeField][Header("ページ数カウントの画像を表示するスプライト(要素0が1ページ以降昇順)")] private List<Sprite> itemImageSprite;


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
        int spriteIndex = currentPage - 1;

        if (pageImage != null && itemImageSprite != null && itemImageSprite.Count > spriteIndex)
        {
            if (spriteIndex >= 0 && itemImageSprite[spriteIndex] != null)
            {
                pageImage.sprite = itemImageSprite[spriteIndex];
                pageImage.gameObject.SetActive(true); // 画像を表示状態にする
            }
        }

        if (itemNameTextMesh != null)
        {
            // テキストをセット
            itemNameTextMesh.text = $"{currentPage}/{totalPages}";
        }


    }




}
