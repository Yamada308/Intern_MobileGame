using System;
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

    
    /// <summary>
    /// 外部からの現在の所持金を取得するためのプロパティ
    /// </summary>
    public int Money => PlayerSaveDataManager.Instance.Data.money;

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
        PlayerSaveDataManager.Instance.Load();

        data = PlayerSaveDataManager.Instance.Data;
    }

    private void Start()
    {
        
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
        PlayerSaveDataManager.Instance.Save();
    }

    
}
