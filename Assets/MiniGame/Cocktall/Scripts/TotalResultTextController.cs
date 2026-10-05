using TMPro;
using UnityEngine;

public class TotalResultTextController : MonoBehaviour
{
    // インスペクターから表示したいTextMeshProを割り当てる枠
    [SerializeField][Header("成功数と失敗数を表示するテキスト")] private TextMeshProUGUI textMeshPro;

    // 表示したい数値の変数
    private int success = 0;   // 成功数
    private int failure = 0;   // 失敗数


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
            textMeshPro.text = $"成功数 {success}\n失敗数 {failure}";
        }
    }

    // 外部合計値参照するためのプロパティ
    // 外部から成功数読み込み用
    public int GetSuccess => success;
    // 外部から失敗数読み込み用
    public int GetFailure => failure;

    // 数値をリセットする
    public void ResetStats()
    {
        success = 0;
        failure = 0;
        
        UpdateText(); // 値が変わったら表示も更新
    }


    // プログラムから成功数を変えるメソッド
    public void AddSuccess()  
    {
        ++success;

        UpdateText(); // 値が変わったら表示も更新
    }

    // プログラムから失敗数を変えるメソッド
    public void AddFailure()
    {
        ++failure;

        UpdateText(); // 値が変わったら表示も更新
    }

}
