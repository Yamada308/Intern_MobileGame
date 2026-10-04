using UnityEngine;

public class ButtonParam : MonoBehaviour
{
    [Header("ボタンパラメータステータス")]
    [SerializeField][Header("甘さ")] private int buttonParamSweetness = 0;  // 甘さ
    [SerializeField][Header("刺激")] private int buttonParamStimulus = 0; // 刺激
    [SerializeField][Header("爽やかさ")] private int buttonParamRefreshness = 0; // 爽やかさ

    [Header("材料の色")]
    [SerializeField] private Color DrinkColor = new Color(0.0f, 0.0f, 0.0f, 0.0f);

    // 外部から数値を参照するためのプロパティ
    public int Sweetness => buttonParamSweetness;
    public int Stimulus => buttonParamStimulus;
    public int Refreshness => buttonParamRefreshness;

    public Color GetColor => DrinkColor;
}
