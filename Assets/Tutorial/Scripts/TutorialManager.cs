using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [SerializeField][Header("表示するイメージ")] private Image pageImage;
    [SerializeField][Header("それぞれで表示するページのスプライト")] private List<Sprite> pageSprite;

    /// <summary>
    /// 外部からページの色々を取得
    /// </summary>
    public List<Sprite> PageSprites => pageSprite;

    /// <summary>
    /// 表示するページ数
    /// </summary>
    public int MaxPageCount => pageSprite.Count;

    public int currentPage = 0;

    private void Awake()
    {
        // --- シングルトンパターンの初期化処理 ---
        if (Instance == null)
        {
            Instance = this;

        }

    }

    public void UpdateTutorialPage()
    {
        pageImage.sprite = pageSprite[currentPage - 1];

    }



}
