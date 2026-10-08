using TMPro;
using UnityEngine;

/// <summary>
/// 倍率の表示担当。「×1.5倍」のような文字を出す。
/// 倍率は決めない(ComboMultiplier の仕事)。ここは見せるだけ。
/// </summary>
public class MultiplierView : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] ComboMultiplier multiplier;
    [SerializeField] TMP_Text multiplierText;

    [Header("設定")]
    [SerializeField] string prefix = "×";        // 数字の前につける文字
    [SerializeField] string suffix = "倍";        // 数字の後ろにつける文字
    [SerializeField] bool hideAtOne = true;       // 1倍のときは表示しない

    void OnEnable()
    {
        multiplier.Changed += Refresh;
    }

    void OnDisable()
    {
        multiplier.Changed -= Refresh;
    }

    void Start()
    {
        Refresh(multiplier.Current);
    }

    void Refresh(float m)
    {
        if (hideAtOne && m <= 1f)
        {
            multiplierText.text = "";
            return;
        }

        // 1.5 → "1.5"、2 → "2"(小数は2桁まで)
        multiplierText.text = prefix + m.ToString("0.##") + suffix;
    }
}
