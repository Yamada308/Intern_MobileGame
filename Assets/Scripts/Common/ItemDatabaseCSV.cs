using System.Collections.Generic;
using UnityEngine;

public enum ItemCategory
{
    NoData,     // 初期や何も入ってない場合
    Headpiece,  // 頭
    Clothes,    // 服
    Pants,      // ズボン
    Goods,      // グッズ
    ScreenCustomization,    // 画面着せ替え
    face,
    talkHead,
    talkPants,
    talkCloth,
    NonCategory,  // カテゴリなし
}

// アイテムデータの構造体/クラス
public class ItemData
{
    public int id;      // アイテムID
    public ItemCategory category; // アイテムのカテゴリ
    public string name; // アイテムの名前
    public string explanation;  // アイテムの説明
    public int price;       // アイテムの値段
    public string AssetsPass;   // アイテムの画像のパス
    public int itemBuyCountMax; // アイテムの購入可能最大数
    public string iconAssetsPass;   // アイコンの画像パス
    public MembershipRankType itemRank;
    public EndingType endingType;
    public string clothesDownAssetsPass;    // 服の後ろレイヤーのパスこれが一番最後になるようにすること

}

public class ItemDatabaseCSV : MonoBehaviour
{

    // 外部から使えるようにシングルトンパターン
    public static ItemDatabaseCSV Instance { get; private set; }

    // アイテムIDからアイテムデータを取得できるようにする辞書
    private Dictionary<int, ItemData> itemDict = new Dictionary<int, ItemData>();


    private void Awake()
    {
        // 自分自身が存在するか確認
        if (Instance == null)   // 存在しないなら作成する
        {
            Instance = this;

            // シーンを跨いでも破棄されないように
            DontDestroyOnLoad(gameObject);

            // 自信を作ったときに最初に一度CSVを読み込む
            LoadCSV();
        }
        else    // 既に存在する場合
        {
            // 自分を破棄する
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// CSVファイルを読み込む
    /// </summary>
    private void LoadCSV()
    {
        // CSVファイルをTextAssetとして読み込む
        TextAsset csvFile = Resources.Load<TextAsset>("Itemlist/ItemList");

        if (csvFile == null)
        {
            Debug.LogError("CSVファイルが見つかりません: Assets/Resources/Itemlist/ItemList.csv");
            return;
        }

        // CSVテキスト全体を改行コードで区切り1行ごとの配列に分割  RemoveEmptyEntriesで空白行を削除
        string[] lines = csvFile.text.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

        // ItemDataのp列の個数を自動で計算
        int rowCount = typeof(ItemData).GetFields().Length;

        // 作った辞書の中身をクリア
        itemDict.Clear();

        // 0行目はヘッダーなので1からスタート
        for (int i = 1; i < lines.Length; i++)  // 1行目から存在する行数すべてを1行ずつ読み込む
        {
            // 1行を,で区切り配列にする
            string[] values = lines[i].Split(',');

            // 列数が足りない行はスキップ
            if (values.Length < rowCount)
            {
                Debug.LogWarning($"{i + 1} 行目のデータ列数が足りません。スキップします。");
                continue;
            }

            // 分割した値を適切な型に変換してインスタンスを作成
            // int.Parse()は文字列を数値に変換する処理
            ItemData item = new ItemData
            {
                id = int.Parse(values[0]),  // intでアイテムIDを取得
                category = System.Enum.TryParse(values[1], true, out ItemCategory parsedCategory)   // アイテムカテゴリーを取得
                           ? parsedCategory : ItemCategory.NonCategory,  // 変換に失敗した場合はNonCategoryを設定
                name = values[2],           // アイテム名を取得
                explanation = values[3],    // アイテム説明を取得
                price = int.Parse(values[4]),   // intでアイテムの値段を取得
                AssetsPass = values[5],     // アイテムの画像などのパスを取得
                itemBuyCountMax = int.Parse(values[6]),
                iconAssetsPass = values[7], // 服の場合に表示するアイコン画像
                itemRank = System.Enum.TryParse(values[8], true, out MembershipRankType rankType)   // メンバーシップランクを取得
                           ? rankType : MembershipRankType.NotRank,
                endingType = System.Enum.TryParse(values[9], true, out EndingType endType)   // エンドタイプを取得
                           ? endType : EndingType.None,
                clothesDownAssetsPass = values.Length > 10 ? values[10] : string.Empty,    // 6番目が存在する場合のみ読み込むほかの項目を追加する場合一番最後に

            };
            

            // アイテムIDの重複を確認し、していなければ辞書に登録する
            if (!itemDict.ContainsKey(item.id))
            {
                // アイテムIDをキーとしてアイテムデータを辞書に追加
                itemDict.Add(item.id, item);
            }
        }

        Debug.Log($"{itemDict.Count} 件のCSVアイテムデータを読み込みました。");
    }

    /// <summary>
    /// アイテムデータを取得する
    /// </summary>
    public ItemData GetItem(int id)
    {
        // アイテム辞書の中に指定されたIDが存在するか確認し、アイテムデータを渡す
        if (itemDict.TryGetValue(id, out var item))
        {
            return item;
        }
        // 存在しない場合はnullを返す
        return null;
    }

    /// <summary>
    /// 指定されたカテゴリに一致するアイテムの一覧を取得する
    /// </summary>
    public List<int> GetItemsByCategory(ItemCategory category)
    {

        // アイテムIDを入れるための空リスト
        List<int> resultList = new List<int>();

        // 辞書内のすべてのアイテムを1つずつチェック
        foreach (var item in itemDict.Values)
        {
            // カテゴリが一致していたらIDをリストに追加
            if (item.category == category)
            {
                resultList.Add(item.id); // ここでIDを追加する
            }
        }

        return resultList;
    }
}