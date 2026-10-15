using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 倍率の表示担当。「×1.5倍」のような文字、または倍率ごとの画像を出す。
/// 倍率は決めない(ComboMultiplier の仕事)。ここは見せるだけ。
/// ・画像で見せるとき: Multiplier Image と Sprites(倍率ごとの画像)を入れる。文字は使わない
/// ・座布団(背景)と画像をまとめて隠したいときは、Visual に、それらを子に持つ親(自分以外)を入れる
/// </summary>
public class MultiplierView : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] ComboMultiplier multiplier;
    [SerializeField] RectTransform visual;      // 任意。座布団と倍率をまとめた親。1倍で隠すときに、これごと隠す(このスクリプトと別のオブジェクトにする)

    [Header("画像で見せる(任意)")]
    [SerializeField] Image multiplierImage;
    [SerializeField] MultiplierSpriteEntry[] sprites;
    [SerializeField] float imageHeight = 0f;   // 0 以外なら、画像の高さをこの値にして、幅は画像の比率で決める(「×」「倍」の画像と横に並べるときに使う。Multiplier Image のアンカーは Stretch にしない)

    [Header("文字で見せる(画像を使わないとき)")]
    [SerializeField] TMP_Text multiplierText;
    [SerializeField] string prefix = "×";        // 数字の前につける文字
    [SerializeField] string suffix = "倍";        // 数字の後ろにつける文字

    [Header("設定")]
    [SerializeField] bool hideAtOne = true;       // 1倍のときは表示しない

    CanvasGroup group;
    float lastValue = 1f;   // 最後に見せた倍率(画像を差し替えたとき、見せ直すために覚えておく)

    /// 今の倍率ごとの画像
    public MultiplierSpriteEntry[] Sprites
    {
        get { return sprites; }
    }

    /// 倍率ごとの画像を差し替える(今の倍率のまま、見た目だけ変わる)
    public void SetSprites(MultiplierSpriteEntry[] entries)
    {
        sprites = entries;
        Refresh(lastValue);
    }

    void Awake()
    {
        if (visual != null)
        {
            group = visual.GetComponent<CanvasGroup>();
            if (group == null) group = visual.gameObject.AddComponent<CanvasGroup>();
        }
    }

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
        lastValue = m;
        bool hidden = hideAtOne && m <= 1f;
        SetVisible(!hidden);

        if (hidden)
        {
            if (multiplierText != null) multiplierText.text = "";
            if (multiplierImage != null) multiplierImage.enabled = false;
            return;
        }

        if (multiplierImage != null)
        {
            Sprite s = FindSprite(m);
            multiplierImage.sprite = s;
            multiplierImage.enabled = s != null;

            if (s != null && imageHeight > 0f)
            {
                float aspect = s.rect.width / s.rect.height;
                multiplierImage.rectTransform.sizeDelta = new Vector2(imageHeight * aspect, imageHeight);
            }
        }

        if (multiplierText != null)
        {
            // 1.5 → "1.5"、2 → "2"(小数は2桁まで)
            multiplierText.text = prefix + m.ToString("0.##") + suffix;
        }
    }

    void SetVisible(bool visible)
    {
        if (group == null) return;

        group.alpha = 0f;
        if (visible) group.alpha = 1f;
    }

    // 倍率に合う画像。ぴったりがなければ、それ以下でいちばん大きい倍率の画像
    Sprite FindSprite(float m)
    {
        if (sprites == null) return null;

        Sprite best = null;
        float bestValue = -1f;
        for (int i = 0; i < sprites.Length; i++)
        {
            MultiplierSpriteEntry e = sprites[i];
            if (e == null || e.sprite == null) continue;

            if (Mathf.Abs(e.multiplier - m) < 0.001f) return e.sprite;
            if (e.multiplier <= m && e.multiplier > bestValue)
            {
                best = e.sprite;
                bestValue = e.multiplier;
            }
        }
        return best;
    }
}
