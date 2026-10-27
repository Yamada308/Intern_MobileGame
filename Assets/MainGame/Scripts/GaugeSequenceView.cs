using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ゲージの画像(光っている矢印が1本ずつ進む。長さ分の枚数)を、拍に合わせて切り替える見た目の担当(GaugeArrowsView と同じ枠に付ける)。
/// 何枚目を出すかは、BeatGauge の進み(StepProgress)だけで決める。時刻は持たない。
/// ・今のテーマ(ChatTheme.Beat)に、この長さ(4・6・8)の連番画像があれば、これを使って、GaugeArrowsView の矢印は隠す
/// ・なければ何もしない(GaugeArrowsView の矢印がそのまま出る)
/// ・アンチ(右から左)は、右向きの画像を左右反転して、枠の右端にそろえる
/// ・放置されて灰色になったら、画像の色を灰色にして止める。スワイプされたら、そのまま止める
/// </summary>
public class GaugeSequenceView : MonoBehaviour
{
    [SerializeField] BeatGauge gauge;
    [SerializeField] GaugeArrowsView arrowsView;        // 空なら、同じオブジェクトから探す
    [SerializeField] ChatThemeProvider themeProvider;   // 空なら、シーンから自動で探す

    RectTransform area;
    Image image;
    BeatStyle style;
    Sprite[] frames;
    bool active;
    bool reversed;
    bool laidOut;   // 枠の大きさが決まって、絵の大きさを計算できたか(それまでは、絵を出さない)
    int beats;
    Vector2 laidOutSize = new Vector2(-1f, -1f);

    void Awake()
    {
        area = (RectTransform)transform;
        if (arrowsView == null) arrowsView = GetComponent<GaugeArrowsView>();
        if (themeProvider == null) themeProvider = FindFirstObjectByType<ChatThemeProvider>();
    }

    void OnEnable()
    {
        if (gauge == null) return;
        gauge.Started += OnStarted;
        gauge.Missed += OnMissed;
    }

    void OnDisable()
    {
        if (gauge == null) return;
        gauge.Started -= OnStarted;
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
        this.beats = beats;
        reversed = false;
        if (arrowsView != null) reversed = arrowsView.Reversed;

        frames = style.GetArrowSequence(beats, reversed);
        active = frames != null && frames.Length > 0;

        if (arrowsView != null) arrowsView.SetHidden(active);

        if (!active)
        {
            if (image != null) image.enabled = false;
            return;
        }

        EnsureImage();
        image.color = style.arrowSeqColor;
        image.sprite = frames[0];
        image.enabled = false;   // 枠の大きさが決まるまで出さない(出すと、一瞬、元の大きさで出てしまう)
        laidOut = false;
        laidOutSize = new Vector2(-1f, -1f);
        Layout();
    }

    void OnMissed()
    {
        if (!active || image == null) return;
        BeatStyle missStyle = style;
        if (missStyle == null) return;
        image.color = missStyle.gaugeMissColor;
    }

    void EnsureImage()
    {
        if (image != null) return;

        GameObject go = new GameObject("ArrowSequence", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);
        image = go.GetComponent<Image>();
        image.raycastTarget = false;
        image.enabled = false;
    }

    void Update()
    {
        if (!active || gauge == null || image == null || !laidOut) return;

        BeatGauge.GaugeState state = gauge.State;
        if (state != BeatGauge.GaugeState.Charging && state != BeatGauge.GaugeState.Filled) return;   // 灰色・スワイプ後は止める

        // 矢印k本目は、始まりから k 拍目(= 判定の時刻に向かって k 本目)に光る。最後の矢印が光り始める瞬間が、判定の時刻
        // 画像は1本目が光った絵から始まるので、最初の1拍は、薄く出して待たせる
        double progress = gauge.StepProgress;
        int index = (int)System.Math.Floor(progress) - 1;
        bool waiting = index < 0;
        if (waiting) index = 0;
        if (index >= frames.Length) index = frames.Length - 1;

        image.sprite = frames[index];
        Color color = style.arrowSeqColor;
        if (waiting) color.a *= style.arrowSeqWaitAlpha;
        image.color = color;
    }

    void LateUpdate()
    {
        if (!active || image == null) return;

        Vector2 now = area.rect.size;
        if (now != laidOutSize) Layout();
    }

    // 絵が描かれている範囲(1920x1080 の画像の中の位置。光のにじみ込み)。4・6・8本の画像ごとに違う
    static Rect GetArtRect(int beats)
    {
        if (beats == 6) return new Rect(404f, 357f, 988f, 383f);
        if (beats == 8) return new Rect(285f, 357f, 1262f, 383f);
        return new Rect(704f, 357f, 688f, 383f);
    }

    // 絵の範囲が、枠に収まる大きさにして、枠の右端にそろえる(良いコメントも、アンチも右端)。
    // 大きさは、いちばん広い8本の絵が収まる倍率で、4・6・8本とも同じにする(矢印1本の大きさが、本数で変わらない)
    void Layout()
    {
        laidOutSize = area.rect.size;
        if (laidOutSize.x <= 1f || laidOutSize.y <= 1f)
        {
            // まだ枠の大きさが決まっていない。決まったら、LateUpdate がもう一度ここへ来る
            laidOut = false;
            image.enabled = false;
            return;
        }
        if (frames == null || frames.Length == 0 || frames[0] == null) return;

        Rect sprite = frames[0].rect;
        if (sprite.width <= 0f || sprite.height <= 0f) return;

        // 元の画像(1920x1080)に対する、絵の範囲の割合(画像を縮小して取り込んでいても同じ割合で使える)
        Rect widest = GetArtRect(8);
        Rect art = GetArtRect(beats);
        float artX = art.x / 1920f;
        float artRight = (art.x + art.width) / 1920f;
        float artTop = art.y / 1080f;
        float artHeight = art.height / 1080f;

        float scaleByHeight = laidOutSize.y / (sprite.height * artHeight);
        float scaleByWidth = laidOutSize.x / (sprite.width * (widest.width / 1920f));
        float scale = scaleByHeight;
        if (scaleByWidth < scale) scale = scaleByWidth;
        if (scale <= 0f) scale = 1f;

        float scaleMul = style.arrowSeqScale;
        if (scaleMul <= 0f) scaleMul = 1f;
        scale *= scaleMul;

        float imageWidth = sprite.width * scale;
        float imageHeight = sprite.height * scale;
        float artCenterTop = artTop + artHeight * 0.5f;
        float y = (artCenterTop - 0.5f) * imageHeight;   // 絵の縦の真ん中を、枠の真ん中にそろえる

        RectTransform r = image.rectTransform;
        r.sizeDelta = new Vector2(imageWidth, imageHeight);
        r.anchorMin = new Vector2(1f, 0.5f);
        r.anchorMax = new Vector2(1f, 0.5f);
        r.pivot = new Vector2(0f, 0.5f);

        if (reversed)
        {
            // 左右反転(ピボットを中心に行われる)。反転した絵の右端 = 元の絵の左端 を、枠の右端にそろえる
            r.localScale = new Vector3(-1f, 1f, 1f);
            r.anchoredPosition = new Vector2(artX * imageWidth, y);
        }
        else
        {
            r.localScale = Vector3.one;
            r.anchoredPosition = new Vector2(-artRight * imageWidth, y);
        }

        laidOut = true;
        image.enabled = true;
    }
}
