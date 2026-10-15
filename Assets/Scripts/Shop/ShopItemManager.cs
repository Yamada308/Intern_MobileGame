using System.Collections.Generic;
using UnityEngine;

public class ShopItemManager : MonoBehaviour
{
    // 他のスクリプトから簡単に呼び出せるようにするためのシングルトンインスタンス
    public static ShopItemManager Instance { get; private set; }

    [SerializeField][Header("アイテムを表示するスロット")] private List<ShopItemIconManager> itemSlots;
    [SerializeField][Header("ページ番号を管理するscript(PageCountManager)")] private PageCountManager pageCountManager;

    private List<int> currentCategoryItemID = new List<int>();  // 現在選択中のカテゴリに含まれる全アイテムのIDリスト
    private int currentPage = 1;                                // 現在表示しているページ番号
    private const int ItemMaxSlot = 9;                          // 1ページあたりに表示する最大アイテム数
    private const int NO_DATA_ITEM_ID = 0;                      // 余り枠や空きスロットに表示するダミーデータ

    void Awake()
    {

        // シングルトンの初期設定（すでに存在していなければ自分を登録、重複していれば破壊する）
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // ページ管理のscriptが入ってなければここで入れる
        if (pageCountManager == null)
        {
            pageCountManager = FindFirstObjectByType<PageCountManager>();
        }
    }

    void Start()
    {
        List<int> startCategoryItemID = new List<int>();
        // ゲーム起動時の初期表示として指定したカテゴリを読み込んで表示する
        startCategoryItemID.AddRange(ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Headpiece));
        startCategoryItemID.AddRange(ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Clothes));
        startCategoryItemID.AddRange(ItemDatabaseCSV.Instance.GetItemsByCategory(ItemCategory.Pants));
        SelectTab(startCategoryItemID);
        
    }

    /// <summary>
    /// タブボタンが押されたときに呼び出され、カテゴリを切り替えてアイテムリストを更新する
    /// </summary>
    /// <param name="category">選択されたアイテムカテゴリ</param>
    public void SelectTab(List<int> CategoryID)
    {
        currentPage = 1;                        // タブが切り替わったらページ番号を1ページ目にリセットする
        currentCategoryItemID.Clear();         // 前のカテゴリのIDリストを一度クリアする

        // 選択されたカテゴリに応じて、CSVデータベースからアイテムIDのリストを取得して格納する
        currentCategoryItemID = CategoryID;
        

        // 取得したアイテムリストを元に画面の表示を更新する
        RefreshPageDisplay();
    }

    /// <summary>
    /// 現在のページとカテゴリに合致するアイテムを、9個のスロットに割り当てて画面を再描画する
    /// </summary>
    public void RefreshPageDisplay()
    {
        // 総ページ数は2
        int totalPages = 2;

        // 現在のページに表示し始めるデータの開始インデックスを計算する
        int startIndex = (currentPage - 1) * ItemMaxSlot;

        // 9個のスロットを1つずつループしてアイテムを割り当てていく
        for (int i = 0; i < itemSlots.Count; ++i)
        {
            int dataIndex = startIndex + i; // 全体リストの中でのデータの位置

            // リストの範囲内であればアイテムIDをセットする
            if (dataIndex < currentCategoryItemID.Count)
            {
                itemSlots[i].SetItemID(currentCategoryItemID[dataIndex]);
            }
            else
            {
                // 9個に満たず枠が余った場合は、ダミーのID 1をセットして空枠にする
                itemSlots[i].SetItemID(NO_DATA_ITEM_ID);
            }

            // 各スロットのアイコン画像や金額テキストの表示を更新させる
            itemSlots[i].UpdateItemIcon();
        }

        pageCountManager.UpdatePageIndicator(currentPage, totalPages);
    }

    /// <summary>
    /// スワイプ操作などから呼び出され、ページを前後に切り替える
    /// </summary>
    /// <param name="direction">進む向き次へなら 1, 前へなら -1</param>
    public void ChangePage(int direction)
    {
        // 総ページ数は2
        int totalPages = 2;

        // 移動先のページ番号を計算する
        int nextPage = currentPage + direction;

        // 移動先のページが1ページ目から2ページ数の範囲内であればページを更新する
        if (nextPage >= 1 && nextPage <= totalPages)
        {
            currentPage = nextPage;
            RefreshPageDisplay(); // 新しいページの表示に更新する
        }
    }
}