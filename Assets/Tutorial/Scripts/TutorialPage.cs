using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPage : MonoBehaviour
{
    public static TutorialPage Instance { get; private set; }

    [SerializeField][Header("ページカウントのイメージ")] private List<Image> pageImage;

    [SerializeField][Header("ページ表示中スプライト")] private Sprite pageOnSprite;
    [SerializeField][Header("ページ非表示中スプライト")] private Sprite pageOffSprite;

    //int pageCount = TutorialManager.Instance.MaxPageCount;

    private void Awake()
    {
        // --- シングルトンパターンの初期化処理 ---
        if (Instance == null)
        {
            Instance = this;

        }

    }

    /// <summary>
    /// ページ数表記イメージ更新
    /// </summary>
    public void UpdatepafeCount()
    {
        for (int i = 0; i < pageImage.Count; ++i)
        {
            // 一度すべての画像をoffにする
            pageImage[i].sprite = pageOffSprite;
        }

        pageImage[TutorialManager.Instance.currentPage - 1].sprite = pageOnSprite;
    }

}
