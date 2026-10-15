using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// 連続成功数の表示担当。数字(文字、または数字の画像)を出し、増えたときに少し弾ませる。
/// 数えるのは ComboCounter の仕事。ここは見せるだけ。
/// ・画像で見せるとき: Combo Number(SpriteNumber)をつなぐ。文字は使わない
/// ・Visual に、座布団と数字をまとめた親(このスクリプトとは別のオブジェクト)を入れると、
///   表示・非表示と弾みを、座布団ごとまとめて行う
/// ・色は、文字のときは連続数で変わる。画像のときは、Tint Number を ON にしたときだけ色を重ねる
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
    [SerializeField] RectTransform visual;       // 任意。座布団と数字をまとめた親。弾ませる・隠すのはこれ
    [SerializeField] SpriteNumber comboNumber;   // 任意。数字の画像で見せる
    [SerializeField] TMP_Text comboText;         // 任意。文字で見せる

    [Header("連続数に応じた色(連続数が大きい順に並べる)")]
    [SerializeField] bool tintNumber = false;    // 画像の数字にも色を重ねるか(文字のときは常に色が変わる)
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
    [SerializeField] int minToShow = 2;           // この連続数以上で表示する(それ未満は隠す)
    [SerializeField] string suffix = " 連続!";     // 文字で見せるとき、数字の後ろにつける文字
    [SerializeField] float popScale = 1.3f;       // 増えたときの弾み(最大の倍率)
    [SerializeField] float popSeconds = 0.15f;    // 弾む時間(秒)

    Coroutine popCo;
    CanvasGroup group;
    Transform popTarget;

    void Awake()
    {
        popTarget = transform;
        if (comboText != null) popTarget = comboText.transform;
        if (comboNumber != null) popTarget = comboNumber.transform;

        if (visual != null)
        {
            popTarget = visual;
            group = visual.GetComponent<CanvasGroup>();
            if (group == null) group = visual.gameObject.AddComponent<CanvasGroup>();
        }
    }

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
        Hide();
    }

    // 隠す
    void Hide()
    {
        if (comboText != null) comboText.text = "";
        if (comboNumber != null) comboNumber.Clear();
        SetVisible(false);
    }

    void SetVisible(bool visible)
    {
        if (group == null) return;

        group.alpha = 0f;
        if (visible) group.alpha = 1f;
    }

    /// 連続成功数が変わったときに呼ばれる
    void OnChanged(int streak, bool increased)
    {
        if (streak < minToShow)
        {
            Hide();
            return;
        }

        SetVisible(true);
        Color color = ColorFor(streak);

        if (comboText != null)
        {
            comboText.color = color;
            comboText.text = streak + suffix;
        }
        if (comboNumber != null)
        {
            comboNumber.Set(streak);
            if (tintNumber) comboNumber.SetTint(color);
        }

        if (!increased) return;
        if (popCo != null) StopCoroutine(popCo);
        popCo = StartCoroutine(Pop());
    }

    // 連続数に合う色。表が空なら白
    Color ColorFor(int combo)
    {
        if (tiers == null || tiers.Length == 0) return Color.white;

        foreach (var t in tiers)
        {
            if (combo >= t.minCombo) return t.text;
        }
        return tiers[tiers.Length - 1].text;
    }

    // 少し大きくして、元の大きさに戻す
    IEnumerator Pop()
    {
        float time = 0f;
        while (time < popSeconds)
        {
            time += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(time / popSeconds);
            float scale = Mathf.Lerp(popScale, 1f, k);
            popTarget.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        popTarget.localScale = Vector3.one;
        popCo = null;
    }
}
