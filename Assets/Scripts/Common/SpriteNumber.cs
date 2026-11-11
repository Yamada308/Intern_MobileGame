using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 整数を、数字の画像を並べて見せる担当(文字の代わり)。どの画面でも使える。
/// 何の数字かは知らない(渡された数字を見せるだけ)。
/// ・Set(数字)         : 表示する
/// ・SetDigits(セット) : 数字の画像セットを差し替える(スキン変更用)
/// ・SetTint(色)       : 全ての桁に色を重ねる
/// 付けたオブジェクトが桁の入れ物になる。桁は自動で作られる(HorizontalLayoutGroup が並べる)。
/// 並びの基準(左寄せ・中央・右寄せ)は、HorizontalLayoutGroup の Child Alignment で決める。
/// </summary>
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(HorizontalLayoutGroup))]
public class SpriteNumber : MonoBehaviour
{
    [Header("画像")]
    [SerializeField] DigitSet digits;
    [SerializeField] float digitHeight = 80f;      // 1桁の高さ(キャンバス単位)。横幅は画像の比率で決まる
    [SerializeField] bool uniformWidth = false;    // ONなら、全ての桁を同じ幅にする(カウントアップで桁がガタつかない)

    [Header("表示")]
    [SerializeField] bool useComma = false;        // 3桁ごとに「,」を入れる(DigitSet に画像があるときだけ)
    [SerializeField, Range(0.1f, 1f)] float commaScale = 0.4f;   // 「,」の大きさ(数字の高さに対する割合)。小さくしたいときは下げる
    [SerializeField, Range(0.2f, 2f)] float suffixScale = 1f;    // 単位(「円」など)の大きさ(数字の高さに対する割合)
    [SerializeField] int minDigits = 1;            // 最低の桁数(3 にすると、5 が 005 になる)
    [SerializeField] Color tint = Color.white;

    [Header("はみ出し対策")]
    [SerializeField, Min(0f)] float maxWidth = 0f;   // 0 以外なら、全体の横幅がこの値を超えたとき、数字・「,」・単位をまとめて縮める(0 なら縮めない)。リザルトなど、枠に収めたい所で使う

    readonly List<Image> cells = new List<Image>();
    HorizontalLayoutGroup layout;
    bool hasValue;
    int lastValue;

    void Awake()
    {
        EnsureLayout();
    }

    void EnsureLayout()
    {
        if (layout != null) return;

        layout = GetComponent<HorizontalLayoutGroup>();
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
    }

    /// 数字を表示する(マイナスは 0 として扱う)
    public void Set(int value)
    {
        EnsureLayout();
        if (value < 0) value = 0;

        hasValue = true;
        lastValue = value;
        Rebuild();
    }

    /// 今の数字の画像セット
    public DigitSet Digits
    {
        get { return digits; }
    }

    /// 数字の画像セットを差し替える(今の数字のまま、見た目だけ変わる)
    public void SetDigits(DigitSet set)
    {
        digits = set;
        if (hasValue) Rebuild();
    }

    /// 全ての桁に色を重ねる(白なら画像そのまま)
    public void SetTint(Color color)
    {
        tint = color;
        for (int i = 0; i < cells.Count; i++)
        {
            cells[i].color = tint;
        }
    }

    /// 何も表示しない
    public void Clear()
    {
        hasValue = false;
        for (int i = 0; i < cells.Count; i++)
        {
            RootOf(cells[i]).gameObject.SetActive(false);
        }
    }

    void Rebuild()
    {
        if (digits == null)
        {
            Clear();
            return;
        }

        // 左の桁から順に、表示する画像を決める
        List<Sprite> sprites = new List<Sprite>();
        string text = lastValue.ToString();
        while (text.Length < minDigits) text = "0" + text;

        for (int i = 0; i < text.Length; i++)
        {
            int remain = text.Length - i;   // この桁より右にある桁数(自分を含む)
            if (useComma && digits.Comma != null && i > 0 && remain % 3 == 0)
            {
                sprites.Add(digits.Comma);
            }
            sprites.Add(digits.GetDigit(text[i] - '0'));
        }

        // 数字の右に、単位の画像(「円」など)をつける
        if (digits.Suffix != null) sprites.Add(digits.Suffix);

        float uniform = digits.MaxAspect();
        float scale = FitScale(sprites, uniform);

        for (int i = 0; i < sprites.Count; i++)
        {
            Image cell = GetCell(i);
            RectTransform root = RootOf(cell);
            Sprite s = sprites[i];
            cell.sprite = s;
            cell.color = tint;
            root.gameObject.SetActive(s != null);
            if (s == null) continue;

            float aspect = s.rect.width / s.rect.height;
            bool isComma = s == digits.Comma;
            bool isSuffix = s == digits.Suffix;
            if (uniformWidth && !isComma && !isSuffix) aspect = uniform;

            float baseHeight = digitHeight * scale;   // 枠に収めるときの縮み(縮まないなら 1)
            float h = baseHeight;
            if (isComma) h = baseHeight * commaScale;
            if (isSuffix) h = baseHeight * suffixScale;

            if (isComma)
            {
                // 「,」は、入れ物の高さを数字と同じにして、画像は下にそろえる(数字の下の線に合わせる)
                root.sizeDelta = new Vector2(h * aspect, baseHeight);
                RectTransform r = cell.rectTransform;
                r.anchorMin = new Vector2(0.5f, 0f);
                r.anchorMax = new Vector2(0.5f, 0f);
                r.pivot = new Vector2(0.5f, 0f);
                r.anchoredPosition = Vector2.zero;
                r.sizeDelta = new Vector2(h * aspect, h);
            }
            else
            {
                // 数字と単位は、入れ物いっぱいに広げる
                root.sizeDelta = new Vector2(h * aspect, h);
                RectTransform r = cell.rectTransform;
                r.anchorMin = Vector2.zero;
                r.anchorMax = Vector2.one;
                r.pivot = new Vector2(0.5f, 0.5f);
                r.offsetMin = Vector2.zero;
                r.offsetMax = Vector2.zero;
            }
        }

        // 余った分は隠す
        for (int i = sprites.Count; i < cells.Count; i++)
        {
            RootOf(cells[i]).gameObject.SetActive(false);
        }
    }

    // 全体が Max Width を超えるときの縮み具合(1 = 縮めない)。幅は、縮めない大きさで一度測って決める
    float FitScale(List<Sprite> sprites, float uniform)
    {
        if (maxWidth <= 0f) return 1f;

        float sum = 0f;
        int count = 0;
        for (int i = 0; i < sprites.Count; i++)
        {
            Sprite s = sprites[i];
            if (s == null) continue;

            float aspect = s.rect.width / s.rect.height;
            bool isComma = s == digits.Comma;
            bool isSuffix = s == digits.Suffix;
            if (uniformWidth && !isComma && !isSuffix) aspect = uniform;

            float h = digitHeight;
            if (isComma) h = digitHeight * commaScale;
            if (isSuffix) h = digitHeight * suffixScale;

            sum += h * aspect;
            count++;
        }
        if (count == 0 || sum <= 0f) return 1f;

        // 桁のあいだの隙間と余白は縮まないので、先に引く
        float fixedWidth = layout.padding.left + layout.padding.right;
        if (count > 1) fixedWidth += layout.spacing * (count - 1);

        float available = maxWidth - fixedWidth;
        if (available <= 0f) return 0.1f;
        if (sum <= available) return 1f;

        return Mathf.Max(0.1f, available / sum);
    }

    // 桁の入れ物(Image の親)を返す
    RectTransform RootOf(Image cell)
    {
        return (RectTransform)cell.transform.parent;
    }

    // 桁の Image を返す(足りなければ作る)
    Image GetCell(int index)
    {
        while (cells.Count <= index)
        {
            // 入れ物(並びの基準)の中に、画像を入れる。「,」を下にそろえるため
            GameObject root = new GameObject("Digit" + cells.Count, typeof(RectTransform));
            root.transform.SetParent(transform, false);

            GameObject go = new GameObject("Image", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(root.transform, false);

            Image img = go.GetComponent<Image>();
            img.raycastTarget = false;
            img.preserveAspect = true;
            cells.Add(img);
        }
        return cells[index];
    }
}
