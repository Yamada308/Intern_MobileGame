using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// 連続成功数の表示担当。「3 連続!」のような文字を出し、増えたときに少し弾ませる。
/// 連続数に応じて、文字の色を変える。
/// 数えるのは ComboCounter の仕事。ここは見せるだけ。
/// </summary>
public class ComboView : MonoBehaviour
{
    [System.Serializable]
    public struct Tier
    {
        public int minCombo;      // この連続数以上
        public Color text;        // 文字色
    }

    [Header("つなぐもの")]
    [SerializeField] ComboCounter counter;
    [SerializeField] TMP_Text comboText;

    [Header("連続数に応じた色(連続数が大きい順に並べる)")]
    [SerializeField]
    Tier[] tiers =
    {
        new Tier { minCombo = 20, text = new Color32(0xE6, 0x2B, 0x2B, 255) }, // 赤
        new Tier { minCombo = 15, text = new Color32(0xE9, 0x1E, 0x63, 255) }, // ピンク
        new Tier { minCombo = 12, text = new Color32(0xF5, 0x7C, 0x00, 255) }, // オレンジ
        new Tier { minCombo = 10, text = new Color32(0xFF, 0xCA, 0x28, 255) }, // 黄色
        new Tier { minCombo = 8,  text = new Color32(0x1D, 0xE9, 0xB6, 255) }, // 緑
        new Tier { minCombo = 5,  text = new Color32(0x00, 0xE5, 0xFF, 255) }, // 水色
        new Tier { minCombo = 0,  text = new Color32(0x1E, 0x88, 0xE5, 255) }, // 青
    };

    [Header("設定")]
    [SerializeField] int minToShow = 2;           // この連続数以上で表示する(それ未満は空にする)
    [SerializeField] string suffix = " 連続!";     // 数字の後ろにつける文字
    [SerializeField] float popScale = 1.3f;       // 増えたときの弾み(最大の倍率)
    [SerializeField] float popSeconds = 0.15f;    // 弾む時間(秒)

    Coroutine popCo;

    void OnEnable()
    {
        counter.Changed += OnChanged;
    }

    void OnDisable()
    {
        counter.Changed -= OnChanged;
    }

    void Start()
    {
        comboText.text = "";
    }

    /// 連続成功数が変わったときに呼ばれる
    void OnChanged(int streak, bool increased)
    {
        if (streak < minToShow)
        {
            comboText.text = "";
            return;
        }

        comboText.color = ColorFor(streak);
        comboText.text = streak + suffix;

        if (!increased) return;
        if (popCo != null) StopCoroutine(popCo);
        popCo = StartCoroutine(Pop());
    }

    // 連続数に合う色。表が空なら今の色のまま
    Color ColorFor(int combo)
    {
        if (tiers == null || tiers.Length == 0) return comboText.color;

        foreach (var t in tiers)
        {
            if (combo >= t.minCombo) return t.text;
        }
        return tiers[tiers.Length - 1].text;
    }

    // 少し大きくして、元の大きさに戻す
    IEnumerator Pop()
    {
        Transform tr = comboText.transform;
        float time = 0f;
        while (time < popSeconds)
        {
            time += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(time / popSeconds);
            float scale = Mathf.Lerp(popScale, 1f, k);
            tr.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        tr.localScale = Vector3.one;
        popCo = null;
    }
}