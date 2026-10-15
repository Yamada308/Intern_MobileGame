using System;
using System.IO;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    //外部からアクセスできるようにするためのシングルトンインスタンス
    public static MoneyManager Instance { get; private set; }

    //所持金が変更されたときに発光されるイベント
    //引数は現在の所持金
    public event Action<int> OnMoneyChanged;

    //実際のデータを保持する構造体/クラス
    PlayerSaveData data;

    //データを保存するパス
    string SavePath
    {
        get
        {
#if UNITY_EDITOR 
            string dir = Path.Combine(Application.dataPath, "Resources/Data/Debug");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "money.json");
#else
            return Path.Combine(Application.persistentDataPath, "SaveData", "money.json");
#endif
        }
    }

    /// <summary>
    /// 外部からの現在の所持金を取得するためのプロパティ
    /// </summary>
    public int Money => data.money;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        //シングルトンインスタンスを設定
        Instance = this;
        DontDestroyOnLoad(gameObject);

        //データをロードする
        Load();
    }

    /// <summary>
    /// 所持金を増やす
    /// </summary>
    /// <param name="amount">負の数は無効</param>
    public void Add(int amount)
    {
        //負の値は無視する
        if (amount <= 0)
        {
            return;
        }

        //所持金を増やす
        data.money += amount;

        // 所持金が上限(999,999,999)より上なら上限にする
        if (data.money >= 999999999)
        {
            data.money = 999999999;
        }

        Changed();
    }

    /// <summary>
    /// 所持金を減らす
    /// </summary>
    /// <param name="amount">負の数は無効</param>
    public void Spend(int amount)
    {
        //負の値は何もしない
        if (amount <= 0)
        {
            return;
        }

        //所持金を減らす
        data.money -= amount;

        // 所持金が0以下だったら0にする
        if (data.money <= 0)
        {
            data.money = 0;
        }

        
        Changed();
        
    }

    /// <summary>
    /// 所持金が変更されたときに呼ばれるメソッド
    /// </summary>
    void Changed()
    {
        //イベントに登録しているリスナーへ新しい所持金を通知する
        OnMoneyChanged?.Invoke(data.money);

        //データを保存する
        Save();
    }

    /// <summary>
    /// データを保存する
    /// </summary>
    public void Save()
    {
        try
        {
            //データをJSON形式に変換して保存する
            string json = JsonUtility.ToJson(data, true);

            //クラッシュ対策用の一時ファイルパスを作成
            string tmp = SavePath+ ".tmp";

            //一時ファイルに書き込む
            File.WriteAllText(tmp,json);

            //既存のファイルがあれば削除する
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }

            File.Move(tmp,SavePath);
        }
        catch(Exception e)
        {
            //エラーが発生した場合はログに出力する
            Debug.LogError($"Failed to save money data: {e}");
        }
    }

    /// <summary>
    /// データをロードする
    /// </summary>
    public void Load()
    {
        try
        {
            //データが存在する場合は読み込む
            if (File.Exists(SavePath))
            {
                data = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(SavePath));
            }
        }
        catch(Exception e)
        {
            //エラーが発生した場合はログに出力する
            Debug.LogError($"Failed to load money data: {e}");
        }
        //データが存在しない場合は新しいデータを作成する
        data ??= new PlayerSaveData();
    }

    /// <summary>
    /// データをきれいにする
    /// </summary>
    public void Clear()
    {
        // メモリ上のデータを新品の状態に新しく作り直す
        data = new PlayerSaveData();

        // 実際に保存されているJSONファイルが存在すれば削除する
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log($"[MoneyManager] セーブファイルを削除しました: {SavePath}");
        }

        // 初期化した状態を即座にファイルとして再保存する
        Save();

        // エディタ上の表示をすぐに更新させる（エディタ実行時のみ）
#if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();
#endif

        // 画面側のUIにも初期化された所持金を通知して反映させる
        Changed();
    }

    //アプリケーションが一時停止したときに呼ばれるメソッド
    void OnApplicationPause(bool pause)
    {
        if(pause)
        {
            Save();
        }
    }

    //アプリケーションが終了したときに呼ばれるメソッド
    void OnApplicationQuit() => Save();
}
