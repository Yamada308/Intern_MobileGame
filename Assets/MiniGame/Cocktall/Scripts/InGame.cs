using System.Collections;
using UnityEngine;

public class InGame : MonoBehaviour
{
    // タスクの目標
    private TaskData taskData;
    // 現在の合計パラメータ
    private ResultTextController resultTextController;
    // キャラクターと注文票の再生成
    private InGameUIController inGameUIController;
    // カクテルの色
    private CocktailColorController cocktailColorController;
    // 成功失敗数のテキスト
    private TotalResultTextController totalResultTextController;
    // 失敗成功のUI
    private ResultUIController resultUIController;

    [SerializeField][Header("完成後のストップ時間(秒数)")] private float stopTime = 1.0f;  // 


    // 入れたドリンクの数を計算
    int drinkCount = 0;

    bool isResult = false;

    bool isSweetness = false;
    bool isStimulus = false;
    bool isRefreshness = false;

    void Awake()
    {
        cocktailColorController = FindFirstObjectByType<CocktailColorController>();

        // 成功失敗数のテキストを取得
        totalResultTextController = FindFirstObjectByType<TotalResultTextController>();

        resultUIController = FindFirstObjectByType<ResultUIController>();
    }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (TimeController.isGameStopped) return;

        // 未取得のコンポーネントがあればシーン内から自動取得を試みる
        if (taskData == null) taskData = FindFirstObjectByType<TaskData>();
        if (resultTextController == null) resultTextController = FindFirstObjectByType<ResultTextController>();
        if (inGameUIController == null) inGameUIController = FindFirstObjectByType<InGameUIController>();


        // それでもまだ生成されていない場合は生成されるまでスキップする
        if (taskData == null || 
            resultTextController == null || 
            inGameUIController == null 
            )
        {
            return;
        }

        if (taskData.RequestSweetness <= resultTextController.AddSweetness &&   // 甘さの目標値が現在の合計を超えていればTrueに
            taskData.RequestStimulation <= resultTextController.AddStimulus &&  // 刺激の目標値が現在の合計を超えていればTrueに
            taskData.RequestRefreshness <= resultTextController.AddRefreshness) // 爽やかさの目標値が現在の合計を超えていればTrueに
        {
            isResult = true;
        }

        // 目標達成であれば成功でリセット
        if (isResult)
        {
            StartCoroutine(SuccessReset());
        }

        // 目標達成できずに入れたドリンクの数が3以上なら失敗でリセット
        else if (drinkCount >= 3)
        {
            StartCoroutine(FailureReset());
        }

    }

    // 入れたドリンクの数を増やす
    public void AddDrinkCount()
    {
        drinkCount++;
    }

    // 入れたドリンクの数を返す
    public int GetDrinkCount()
    {
        return drinkCount;
    }

    // 入れたドリンクの数をリセット
    public void ResetDrinkCount()
    {
        drinkCount = 0;
    }

    // 成功でリセット
    public IEnumerator SuccessReset()
    {
        // 成功UI表示
        resultUIController.ShowSuccess();

        // 一拍置く
        TimeController.Instance.StopGameForSeconds(stopTime);

        // 指定した秒数分プログラムの実行をストップさせる
        yield return new WaitForSecondsRealtime(stopTime);

        // 成功数を増やす
        totalResultTextController.AddSuccess();

        DrinkReset();

        isResult = false;

    }

    // 失敗でリセット
    public IEnumerator FailureReset()
    {
        // 失敗UI表示
        resultUIController.ShowFailure();

        // 一拍置く
        TimeController.Instance.StopGameForSeconds(stopTime);

        // 指定した秒数分プログラムの実行をストップさせる
        yield return new WaitForSecondsRealtime(stopTime);

        // 失敗数を増やす
        totalResultTextController.AddFailure();

        DrinkReset();
    }

    // いろいろリセット
    public void DrinkReset()
    {
        // 合計値をリセットする
        resultTextController.ResetStats();

        // シーン内のすべての ButtonEvent を取得して一括リセット
        ButtonEvent[] allButtons = FindObjectsByType<ButtonEvent>(FindObjectsSortMode.None);
        foreach (var btn in allButtons)
        {
            btn.ResetButtonState();
        }

        // 入れたドリンクの数をリセット
        ResetDrinkCount();

        // カクテルの色をリセット
        cocktailColorController.ResetCoktall();

        // 成功失敗のUIを非表示
        resultUIController.HideAll();

        // すべての値が目標値を超えていたら次のキャラクター及び注文票に行く
        inGameUIController.ChangeTaskAndCharacter();

        taskData = null;
    }
}
