using UnityEngine;

public class ButtonEvent : MonoBehaviour
{
    ResultTextController resultTextController;
    private ButtonParam myParam;


    // 現在の合計パラメータ
    private int currentSweetness = 0;
    private int currentStimulus = 0;
    private int currentRefreshness = 0;

    void Awake()
    {
        // 自身についている ButtonParam を取得
        myParam = GetComponent<ButtonParam>();

        // シーン内の ResultTextController を自動取得
        if (resultTextController == null)
        {
            resultTextController = FindFirstObjectByType<ResultTextController>();
        }
    }

    // ボタンの OnClick から呼び出すメソッド（引数 index で何番目のボタンか指定）
    public void PushButton()
    {
        if (myParam != null && resultTextController != null)
        {
            // 自分のパラメータを ResultTextController の AddStats へ送る
            resultTextController.AddStats(myParam.Sweetness, myParam.Stimulus, myParam.Refreshness);
        }
    }

}
