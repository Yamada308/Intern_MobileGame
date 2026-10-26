using System;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    //外部からアクセスできるようにするためのシングルトンインスタンス
    public static MoneyManager Instance { get; private set; }

    //所持金が変更されたときに発光されるイベント
    //引数は現在の所持金
    public event Action<int> OnMoneyChanged;

    /// <summary>
    /// 外部からの現在の所持金を取得するためのプロパティ
    /// </summary>
    public int Money
    {
        get
        {
            if (PlayerSaveDataManager.Instance == null || PlayerSaveDataManager.Instance.Data == null)
                return 0;
            return PlayerSaveDataManager.Instance.Data.money;
        }
    }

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

    }

    private void Start()
    {
        // 起動時に現在の所持金をUI等に通知する
        OnMoneyChanged?.Invoke(Money);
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
        var data = PlayerSaveDataManager.Instance.Data;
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
        var data = PlayerSaveDataManager.Instance.Data;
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
        OnMoneyChanged?.Invoke(Money);

        MoneyText.Instance.UpdateMoneyText();

        //データを保存する
        PlayerSaveDataManager.Instance.Save();
    }

    
}
