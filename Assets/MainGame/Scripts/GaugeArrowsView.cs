using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ゲージの矢印を並べて、点灯・灰色を切り替える見た目の担当(コメントの右半分の枠に付ける)。
/// 時刻や点灯の本数は BeatGauge が決める。ここは、それを矢印の絵にするだけ。
/// 矢印の画像・色・大きさは、今のテーマ(ChatTheme.Beat)が決める。
/// テーマの値が未設定(0や透明)のときは、標準の値で出す。
/// 枠の高さが0にならないよう、最低の高さ(minHeight)を自動で付ける。
/// </summary>
public class GaugeArrowsView : MonoBehaviour
{
    [SerializeField] BeatGauge gauge;
    [SerializeField] ChatThemeProvider themeProvider;   // 空なら、シーンから自動で探す
    [SerializeField] float minHeight = 40f;             // 枠の最低の高さ(HorizontalLayoutGroup の中で潰れないように)

    RectTransform area;
    Image[] arrows = new Image[0];
    BeatStyle style;
    int length;
    Color litColor;
    Color offColor;
    Color missColor;
    float maxSize;
    bool leaveTrail;   // ON: 通ったあとも点灯が残る / OFF: 光るのは1本だけ
    bool reversed;   // ON: 右から左へ光る(矢印も左向き)。アンチコメント用
    bool hidden;     // ON: 矢印を隠す(連番画像のほうを使うとき)
    Vector2 laidOutSize = new Vector2(-1f, -1f);

    void Awake()
    {
        area = (RectTransform)transform;
        if (themeProvider == null) themeProvider = FindFirstObjectByType<ChatThemeProvider>();

        LayoutElement element = GetComponent<LayoutElement>();
        if (element == null) element = gameObject.AddComponent<LayoutElement>();
        if (element.minHeight < minHeight) element.minHeight = minHeight;
        if (element.flexibleWidth < 1f) element.flexibleWidth = 1f;
    }

    /// 光る向きがアンチ(右から左)か
    public bool Reversed
    {
        get { return reversed; }
    }

    /// 矢印を隠す・出す(連番画像を使うときは隠す。GaugeSequenceView が呼ぶ)
    public void SetHidden(bool value)
    {
        hidden = value;
        for (int i = 0; i < arrows.Length; i++)
        {
            arrows[i].enabled = !hidden;
        }
    }

    /// 光る向きを決める(Right = 左から右へ / Left = 右から左へ)。ゲージが始まる前に呼ぶ
    public void SetDirection(SwipeDirection direction)
    {
        reversed = direction == SwipeDirection.Left;
    }

    void OnEnable()
    {
        if (gauge == null) return;
        gauge.Started += OnStarted;
        gauge.ArrowLit += OnArrowLit;
        gauge.Missed += OnMissed;
    }

    void OnDisable()
    {
        if (gauge == null) return;
        gauge.Started -= OnStarted;
        gauge.ArrowLit -= OnArrowLit;
        gauge.Missed -= OnMissed;
    }

    BeatStyle CurrentStyle()
    {
        if (themeProvider != null && themeProvider.Current != null && themeProvider.Current.Beat != null)
        {
            return themeProvider.Current.Beat;
        }
        return new BeatStyle();
    }

    void OnStarted(int beats)
    {
        style = CurrentStyle();
        BeatStyle defaults = new BeatStyle();
        length = beats;

        maxSize = style.gaugeArrowMaxSize;
        if (maxSize <= 0f) maxSize = defaults.gaugeArrowMaxSize;

        leaveTrail = style.gaugeLeaveTrail;
        litColor = style.GetLitColor(beats);
        if (litColor.a <= 0.01f) litColor = defaults.gaugeLitColor;

        offColor = style.gaugeOffColor;
        if (offColor.a <= 0.01f) offColor = defaults.gaugeOffColor;

        missColor = style.gaugeMissColor;
        if (missColor.a <= 0.01f) missColor = defaults.gaugeMissColor;

        Rebuild(beats);
        Paint(0);
    }

    void LateUpdate()
    {
        if (length <= 0 || style == null) return;

        Vector2 now = area.rect.size;
        if (now != laidOutSize) Layout();
    }

    void OnArrowLit(int count)
    {
        Paint(count);
    }

    void OnMissed()
    {
        for (int i = 0; i < arrows.Length; i++)
        {
            arrows[i].color = missColor;
        }
    }

    void Rebuild(int beats)
    {
        Sprite sprite = style.gaugeArrowSprite;
        if (sprite == null) sprite = ArrowSprite.Get();

        if (arrows.Length < beats)
        {
            Image[] grown = new Image[beats];
            for (int i = 0; i < arrows.Length; i++) grown[i] = arrows[i];
            for (int i = arrows.Length; i < beats; i++)
            {
                GameObject go = new GameObject("Arrow" + i, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(transform, false);
                Image image = go.GetComponent<Image>();
                image.raycastTarget = false;
                RectTransform r = image.rectTransform;
                r.anchorMin = new Vector2(0f, 0.5f);
                r.anchorMax = new Vector2(0f, 0.5f);
                r.pivot = new Vector2(0.5f, 0.5f);
                grown[i] = image;
            }
            arrows = grown;
        }

        for (int i = 0; i < arrows.Length; i++)
        {
            bool used = i < beats;
            arrows[i].gameObject.SetActive(used);
            if (used) arrows[i].sprite = sprite;
        }

        Layout();
    }

    void Layout()
    {
        laidOutSize = area.rect.size;

        float width = laidOutSize.x;
        float height = laidOutSize.y;
        if (height <= 0f) height = minHeight;   // レイアウトが決まる前でも0にしない
        float size = Mathf.Min(maxSize, height, width / length);
        if (size < 0f) size = 0f;
        float total = size * length;
        float left = (width - total) * 0.5f;

        float flip = 1f;
        if (reversed) flip = -1f;

        for (int i = 0; i < length && i < arrows.Length; i++)
        {
            int slot = i;
            if (reversed) slot = length - 1 - i;   // 逆向きは、右端から数える
            arrows[i].rectTransform.sizeDelta = new Vector2(size, size);
            arrows[i].rectTransform.localScale = new Vector3(flip, 1f, 1f);
            arrows[i].rectTransform.anchoredPosition = new Vector2(left + size * slot + size * 0.5f, 0f);
        }
    }

    void Paint(int litCount)
    {
        for (int i = 0; i < arrows.Length; i++)
        {
            arrows[i].enabled = !hidden;
        }

        for (int i = 0; i < length && i < arrows.Length; i++)
        {
            bool lit = i == litCount - 1;                  // 光るのは、今の1本だけ
            if (leaveTrail) lit = i < litCount;            // 残す設定のときは、ここまで全部
            if (lit) arrows[i].color = litColor;
            else arrows[i].color = offColor;
        }
    }
}
