using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// ==========================================
// データ構造の定義
// ==========================================

/// <summary>
/// 所持アイテム1つ分のデータ（IDと個数）
/// [Serializable] を付けることで JsonUtility での保存やインスペクター表示が可能になる
/// </summary>
[Serializable]public class InventoryItem
{
    public int itemID; // アイテムのID（マスターデータ「ItemDatabaseCSV」のIDと対応）
    public int count;  // そのアイテムの所持個数

    // コンストラクタ：インスタンス生成時にIDと個数をセットする
    public InventoryItem(int id, int count)
    {
        this.itemID = id;
        this.count = count;
    }
}

/// <summary>
/// JSONファイル全体を包むデータ構造
/// JsonUtility は List<T> 単体を直接JSON化できないため、このクラスを外箱として使用する
/// </summary>
[Serializable]public class SaveData
{
    // 所持アイテムのリスト
    public List<InventoryItem> inventory = new List<InventoryItem>();
}

// ==========================================
// セーブ・ロード処理を行うコンポーネント
// ==========================================

public class ItemDataSaveManager : MonoBehaviour
{
    // 外部からどこでもアクセスの出来るシングルトンインスタンス
    public static ItemDataSaveManager Instance { get; private set; }

    // 現在ゲーム内で保持している所持データ
    public SaveData saveData = new SaveData();

    // ファイル保存先のパスを保持する変数
    private string folderPath; // フォルダのパス
    private string filePath;   // JSONファイルのフルパス

    private void Awake()
    {
        // --- シングルトンパターンの初期化処理 ---
        if (Instance == null)
        {
            Instance = this;

            // シーン切り替え時にもこのオブジェクトが破壊されないように保護
            DontDestroyOnLoad(gameObject);


#if UNITY_EDITOR
            // プロジェクト内に保存するパスを指定
            folderPath = Path.Combine(Application.dataPath, "Resources/Data/Debug");
            filePath = Path.Combine(folderPath, "AcquiredItemeData.json");
#else
            // OSごとの安全な書き込み領域のパスを取得
            folderPath = Path.Combine(Application.persistentDataPath, "SaveData");

            // フォルダパスとファイル名を結合してフルパスを作成
            filePath = Path.Combine(folderPath, "AcquiredItemeData.json");
#endif

            // 起動時に保存済みのデータがあれば読み込みを行う
            LoadGameData();
        }
        else
        {
            // 重複したインスタンスが存在する場合は自分自身を破棄
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// アイテムを購入・取得したときに呼び出すメソッド
    /// </summary>
    /// <param name="itemID">追加するアイテムのID</param>
    /// <param name="amount">追加する個数</param>
    public void AddItem(int itemID, int amount)
    {
        // すでに所持リスト（inventory）内に同じIDのアイテムが存在するか検索
        InventoryItem existingItem = saveData.inventory.Find(item => item.itemID == itemID);

        if (existingItem != null)
        {
            // すでに所持している場合は、個数だけを加算する
            existingItem.count += amount;
        }
        else
        {
            // まだ持っていないアイテムの場合は、リストに新規要素として追加する
            saveData.inventory.Add(new InventoryItem(itemID, amount));
        }

        // データを更新したタイミングで自動的にJSONファイルへ上書き保存する
        SaveGameData();
    }

    /// <summary>
    /// 現在の所持データを JSON ファイルに書き出して保存する
    /// </summary>
    public void SaveGameData()
    {
        // 保存先のフォルダが存在しない場合は自動作成する
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // C#のオブジェクトをJSON形式の文字列に変換する (第2引数 true で見やすく整形)
        string json = JsonUtility.ToJson(saveData, true);

        // 指定したパスのファイルに JSON 文字列を書き込む（既存ファイルがあれば上書き）
        File.WriteAllText(filePath, json);

        Debug.Log($"[SaveManager] データを保存しました: {filePath}");
    }

    /// <summary>
    /// JSON ファイルからデータを読み込み、C#のオブジェクトに復元する
    /// </summary>
    public void LoadGameData()
    {
        // セーブファイルが既に存在しているか確認
        if (File.Exists(filePath))
        {
            // ファイルからJSON文字列をすべて読み出す
            string json = File.ReadAllText(filePath);

            // JSON 文字列からC#のSaveDataクラスに変換して復元する
            saveData = JsonUtility.FromJson<SaveData>(json);

            //Debug.Log("[SaveManager] AcquiredItemeData.json から読み込みました。");
        }
        else
        {
            // ファイルが存在しない場合は空のSaveDataを新規作成する
            Debug.Log("[SaveManager] 新しいセーブデータを作成します。");
            saveData = new SaveData();
        }
    }

    /// <summary>
    /// Jsonの中身を空にする
    /// </summary>
    public void Clear()
    {
        // メモリ上の所持アイテムリストを空っぽに初期化する
        saveData = new SaveData();

        // 実際に保存されているJSONファイルが存在すれば削除する
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            Debug.Log($"[SaveManager] インベントリのセーブファイルを削除しました: {filePath}");
        }

        // 空になった状態をファイルとして再保存する
        SaveGameData();


        Debug.Log("[SaveManager] データをリセット（クリア）しました。");
    }


    /// <summary>
    /// 指定したアイテムIDの所持数を取得する
    /// </summary>
    public int GetItemCount(int itemID)
    {
        // 念の為最新の状態をロードしてから探してもらう
        LoadGameData();

        // インベントリの中から一致するIDを探す
        InventoryItem item = saveData.inventory.Find(x => x.itemID == itemID);

        if (item != null)
        {
            return item.count; // 見つかったら所持数を返す
        }

        return 0; // 持っていなければ0を返す
    }
}