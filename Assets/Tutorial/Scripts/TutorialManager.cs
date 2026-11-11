using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [SerializeField][Header("表示するイメージ")] private Image pageImage;
    [SerializeField][Header("それぞれで表示するページのスプライト")] private List<Sprite> pageSprite;

    [SerializeField][Header("trueにすると最後のスワイプでゲームシーンに飛ぶ")] public bool isScene = false;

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

        

        
        pageImage.sprite = pageSprite[currentPage];
        

    }


    /// <summary>
    /// チュートリアルがまだ見視聴であればセーブデータのリストに見たことを覚えさせる
    /// </summary>
    public void SaveUnlockedTutorial()
    {
        var saveData = PlayerSaveDataManager.Instance.Data;

        // セーブデータのチュートリアルフラグを更新
        saveData.isTutorial = true;

        // PlayerSaveDataManager の Save() を呼んでファイルに書き出す
        PlayerSaveDataManager.Instance.Save();

    }

}


