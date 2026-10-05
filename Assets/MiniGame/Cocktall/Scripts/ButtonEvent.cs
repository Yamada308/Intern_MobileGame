using UnityEngine;

public class ButtonEvent : MonoBehaviour
{
    ResultTextController resultTextController;
    private ButtonParam myParam;
    private InGame inGame;
    private CocktailColorController cocktailColorController;


    // 現在の合計パラメータ
    private int currentSweetness = 0;
    private int currentStimulus = 0;
    private int currentRefreshness = 0;

    // ボタンが押されたかフラグ
    bool isButtonPushed = false;

    void Awake()
    {
        // 自身についている ButtonParam を取得
        myParam = GetComponent<ButtonParam>();

        // InGame スクリプトを取得
        inGame = FindFirstObjectByType<InGame>();

        cocktailColorController = FindFirstObjectByType<CocktailColorController>();

        // シーン内の ResultTextController を自動取得
        if (resultTextController == null)
        {
            resultTextController = FindFirstObjectByType<ResultTextController>();
        }
    }

    // ボタンの OnClick から呼び出すメソッド（引数 index で何番目のボタンか指定）
    public void PushButton()
    {
        // ゲームが停止中なら処理しない
        if (TimeController.isGameStopped) return;

        // ボタンが押されて無ければ処理を実行
        if (!isButtonPushed)
        {

            if (myParam != null)
            {
                if (resultTextController != null)
                {
                    // 自分のパラメータを ResultTextController の AddStats へ送る
                    resultTextController.AddStats(myParam.Sweetness, myParam.Stimulus, myParam.Refreshness);
                }

                // myParam が null でないことが保証された中で呼ぶ
                if (cocktailColorController != null)
                {
                    // カクテルの色を変更
                    cocktailColorController.SetCoktall(myParam.GetColor);
                }
            }


            inGame.AddDrinkCount();  // 入れたドリンクの数を増やす

            // ボタンが押された記録
            isButtonPushed = true;
        }
    }

    public void ResetButtonState()
    {
        isButtonPushed = false;
    }

}
