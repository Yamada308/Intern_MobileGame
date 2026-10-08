using System;
using System.IO;
using UnityEditor.UIElements;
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
            string dir = Path.Combine(Application.dataPath, "Data");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "money.json");
#else
            return Path.Combine(Application.persistentDataPath, "money.json");
#endif
        }
    }

    //外部からの現在の所持金を取得するためのプロパティ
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

    //所持金を増やす
    public void Add(int amount)
    {
        //負の値は無視する
        if (amount <= 0)
        {
            return;
        }

        //所持金を増やす
        data.money += amount;
        Changed();
    }

    //所持金を減らす
    public bool TrySpend(int amount)
    {
        //負の値や所持金が足りない場合は失敗
        if (amount <= 0 || data.money < amount)
        {
            return false;
        }

        //所持金を減らす
        data.money -= amount;
        Changed();
        return true;
    }

    //所持金が変更されたときに呼ばれるメソッド
    void Changed()
    {
        //イベントに登録しているリスナーへ新しい所持金を通知する
        OnMoneyChanged?.Invoke(data.money);

        //データを保存する
        Save();
    }

    //データを保存する
    public void Save()
    {
        try
        {
            //データをJSON形式に変換して保存する
            string json = JsonUtility.ToJson(data,true);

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

    //データをロードする
    void Load()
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
