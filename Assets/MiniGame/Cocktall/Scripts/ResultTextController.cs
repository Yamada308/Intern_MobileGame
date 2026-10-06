using UnityEngine;
using TMPro; // TextMeshProを使うために必須

public class ResultTextController : MonoBehaviour
{
    // インスペクターから表示したいTextMeshProを割り当てる枠
    [SerializeField][Header("入れた材料の合計を表示するテキスト")] private TextMeshProUGUI textMeshPro;

    // 表示したい数値の変数
    private int sweetness = 0;   // 甘さ
    private int stimulus = 0;   // 刺激
    private int refreshness = 0; // 爽やかさ
    

    void Start()
    {
        // 最初の表示を更新
        UpdateText();
    }

    // テキストの表示内容を更新するメソッド
    public void UpdateText()
    {
        if (textMeshPro != null)
        {
            // 数値を変数からテキストに整形してセット
            textMeshPro.text = $"甘さ {sweetness}\n刺激 {stimulus}\n爽やかさ {refreshness}";
        }
    }

    // ボタンから送られてきた各数値を加算して表示更新する
    public void AddStats(int addSweetness, int addStimulus, int addRefreshness)
    {
        sweetness += addSweetness;
        stimulus += addStimulus;
        refreshness += addRefreshness;

        UpdateText(); // 値が変わったら表示も更新
    }

    // 外部合計値参照するためのプロパティ
    // 外部から甘さ読み込み用
    public int AddSweetness => sweetness;
    // 外部から刺激読み込み用
    public int AddStimulus => stimulus;
    // 外部から爽やかさ読み込み用
    public int AddRefreshness => refreshness;

    // 合計数値をリセットする
    public void ResetStats()
    {
        sweetness = 0;
        stimulus = 0;
        refreshness = 0;
        UpdateText(); // 値が変わったら表示も更新
    }


    // プログラムから甘さを変えるメソッド
    public void SetSweetness(int value)
    {
        sweetness = value;
        UpdateText(); // 値が変わったら表示も更新
    }

    // プログラムから刺激を変えるメソッド
    public void SetStimulus(int value)
    {
        stimulus = value;
        UpdateText(); // 値が変わったら表示も更新
    }

    // プログラムから爽やかさを変えるメソッド
    public void SetRefreshness(int value)
    {
        refreshness = value;
        UpdateText(); // 値が変わったら表示も更新
    }

    
}