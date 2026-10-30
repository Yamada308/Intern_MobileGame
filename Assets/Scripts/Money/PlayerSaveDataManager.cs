using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class PlayerSaveData
{
    public int version = 1;
    public int money = 0;
    public MembershipRankType membershipRank = MembershipRankType.NotRank;
    public List<EndingType> unlockedEnding = new List<EndingType>();
    public string lastRank = "";   // rank of the last play ("S" / "A" / "B"). written by RankRecorder in the result scene
    public bool isTutorial = false;

}


public class PlayerSaveDataManager : MonoBehaviour
{

    //外部からアクセスできるようにするためのシングルトンインスタンス
    public static PlayerSaveDataManager Instance { get; private set; }

    // 実際のデータを保持するインスタンス
    private PlayerSaveData data = new PlayerSaveData();

    // 外部からデータを安全に参照するためのプロパティ
    public PlayerSaveData Data => data;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        //シングルトンインスタンスを設定
        Instance = this;

        // シーンを跨いでも壊されないように
        DontDestroyOnLoad(gameObject);

        //データをロードする
        Load();
    }

    //データを保存するパス
    string SavePath
    {
        get
        {
#if UNITY_EDITOR 
            string dir = Path.Combine(Application.dataPath, "Resources/Data/Debug");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "PlayerSaveData.json");
#else
            return Path.Combine(Application.persistentDataPath, "SaveData", "PlayerSaveData.json");
#endif
        }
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
            string tmp = SavePath + ".tmp";

            //一時ファイルに書き込む
            File.WriteAllText(tmp, json);

            //既存のファイルがあれば削除する
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }

            File.Move(tmp, SavePath);
        }
        catch (Exception e)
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
        catch (Exception e)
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

        
    }

    //アプリケーションが一時停止したときに呼ばれるメソッド
    void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            Save();
        }
    }

    //アプリケーションが終了したときに呼ばれるメソッド
    void OnApplicationQuit() => Save();
}


