using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// スワイプされたとき、その行からスワイプした向きへ、花びらと風を流す担当(ゲームのシーンに置く)。
/// 見た目(画像・色・数・大きさ・時間)は、今のテーマ(ChatTheme.SwipeEffect)が決める。ここは、動かすだけ。
/// いつ出すか: SwipeJudge の RowSwiped(スワイプが判定されたとき)。無念のときは、Play On Munen が ON のときだけ。
/// 判定や点数は知らない。
/// 使い方: 全画面の空の RectTransform(Effect Layer)を、いちばん手前に置いてつなぐ(Raycast は受けない)。
/// </summary>
public class SwipeEffectPlayer : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] SwipeJudge judge;
    [SerializeField] RectTransform effectLayer;        // 演出を出す場所(画面全体の、いちばん手前)
    [SerializeField] ChatThemeProvider themeProvider;  // 空なら、シーンから自動で探す

    [Header("設定")]
    [SerializeField] bool playOnMunen = false;         // ON: 無念(外れ・方向ミス)のスワイプでも出す

    class Piece
    {
        public Image image;
        public Vector2 from;
        public Vector2 to;
        public float startSize;
        public float endSize;
        public float delay;
        public float seconds;
        public float elapsed;
        public float spin;
        public Color color;
        public bool wind;
    }

    readonly List<Piece> active = new List<Piece>();
    readonly Stack<Image> pool = new Stack<Image>();
    readonly Stack<SpriteSequencePlayer> sequencePool = new Stack<SpriteSequencePlayer>();

    void Awake()
    {
        if (judge == null) judge = FindFirstObjectByType<SwipeJudge>();
        if (themeProvider == null) themeProvider = FindFirstObjectByType<ChatThemeProvider>();
    }

    void OnEnable()
    {
        if (judge != null) judge.RowSwiped += OnRowSwiped;
    }

    void OnDisable()
    {
        if (judge != null) judge.RowSwiped -= OnRowSwiped;
    }

    void OnRowSwiped(SwipeableRow row, SwipeDirection direction, TimingGrade grade)
    {
        if (effectLayer == null || row == null) return;
        if (grade == TimingGrade.Munen && !playOnMunen) return;

        SwipeEffectStyle style = CurrentStyle();
        if (style == null || !style.enabled) return;

        float sign = 1f;
        if (direction == SwipeDirection.Left) sign = -1f;

        // 左(アンチ)は専用の画像があればそれを、なければ右用の画像を左右反転して使う
        Sprite[] sequence = style.frames;
        bool flip = sign < 0f;
        if (sign > 0f) flip = style.framesFlip;
        if (sign < 0f && style.framesBad != null && style.framesBad.Length > 0)
        {
            sequence = style.framesBad;
            flip = style.framesBadFlip;
        }

        bool hasFrames = sequence != null && sequence.Length > 0;
        if (hasFrames) PlayFrames(style, sequence, flip, sign, row);

        // 連番画像があるときは、仮の花びらと風は出さない(petalsWithFrames が ON のときだけ重ねる)
        if (hasFrames && !style.petalsWithFrames) return;

        Vector2 origin = effectLayer.InverseTransformPoint(row.transform.position);
        SpawnPetals(style, origin, sign);
        SpawnWind(style, origin, sign);
    }

    // 連番画像の演出を、スワイプした行に沿って出す(行の幅に画像の幅を合わせて、行の縦の真ん中に置く。左へのスワイプは、必要なら左右を逆にする)
    void PlayFrames(SwipeEffectStyle style, Sprite[] sequence, bool flip, float swipeSign, SwipeableRow row)
    {
        SpriteSequencePlayer player = TakeSequence();
        Image image = player.GetComponent<Image>();
        image.color = style.framesColor;

        // 行の四隅を、演出の層の座標に直して、行の幅と真ん中を測る
        RectTransform rowRect = (RectTransform)row.transform;
        Vector3[] corners = new Vector3[4];
        rowRect.GetWorldCorners(corners);
        Vector2 bottomLeft = effectLayer.InverseTransformPoint(corners[0]);
        Vector2 topRight = effectLayer.InverseTransformPoint(corners[2]);
        float rowWidth = Mathf.Abs(topRight.x - bottomLeft.x);
        Vector2 center = (bottomLeft + topRight) * 0.5f;
        center.x -= row.SlideOffset;   // スワイプで横にずれた分を戻して、行が元あった場所にそろえる

        // 絵が描かれている範囲(framesArtArea)の高さが、行の高さと同じになるように、画像を縦横比のまま大きくする
        float rowHeight = Mathf.Abs(topRight.y - bottomLeft.y);
        Rect art = style.framesArtArea;
        if (art.width <= 0.01f || art.height <= 0.01f) art = new Rect(0.029f, 0.077f, 0.944f, 0.64f);

        float scale = style.framesScale;
        if (scale <= 0f) scale = 1f;

        float spriteAspect = 9f / 16f;   // 縦 / 横
        if (sequence[0] != null && sequence[0].rect.width > 0f)
        {
            spriteAspect = sequence[0].rect.height / sequence[0].rect.width;
        }

        float imageHeight = rowHeight * scale / art.height;
        float imageWidth = imageHeight / spriteAspect;

        // 絵の左右の位置。右へのスワイプは行の左端から、左へのスワイプ(反転)は行の右端から始める
        float artCenterX = art.x + art.width * 0.5f;
        float artLeftX = art.x;
        if (flip)
        {
            artCenterX = 1f - artCenterX;
            artLeftX = 1f - (art.x + art.width);
        }
        float artCenterY = art.y + art.height * 0.5f;

        float rowLeft = center.x - rowWidth * 0.5f;
        float rowRight = center.x + rowWidth * 0.5f;
        float imageCenterX = center.x - (artCenterX - 0.5f) * imageWidth;   // 絵の真ん中を、行の真ん中にそろえる
        if (style.framesAlignToStart)
        {
            if (flip) imageCenterX = rowRight - (artLeftX + art.width - 0.5f) * imageWidth;   // 絵の右端を、行の右端にそろえる
            else imageCenterX = rowLeft - (artLeftX - 0.5f) * imageWidth;                     // 絵の左端を、行の左端にそろえる
        }
        float imageCenterY = center.y - (artCenterY - 0.5f) * imageHeight + style.framesOffsetY;

        RectTransform r = image.rectTransform;
        r.sizeDelta = new Vector2(imageWidth, imageHeight);
        r.anchoredPosition = new Vector2(imageCenterX, imageCenterY);
        float flipX = 1f;
        if (flip) flipX = -1f;
        r.localScale = new Vector3(flipX, 1f, 1f);

        float seconds = style.framesSeconds;
        if (seconds <= 0f) seconds = 1.2f;
        // スワイプの向き(右 = +、左 = -)へ、行の幅 × framesDriftRows だけ流す
        float drift = rowWidth * style.framesDriftRows * swipeSign;   // 画像を反転したかどうかではなく、スワイプの向きで決める
        player.Play(sequence, seconds, drift);
    }

    SpriteSequencePlayer TakeSequence()
    {
        if (sequencePool.Count > 0)
        {
            SpriteSequencePlayer pooled = sequencePool.Pop();
            pooled.gameObject.SetActive(true);
            return pooled;
        }

        GameObject go = new GameObject("SwipeFrames", typeof(RectTransform), typeof(Image), typeof(SpriteSequencePlayer));
        go.transform.SetParent(effectLayer, false);
        Image image = go.GetComponent<Image>();
        image.raycastTarget = false;
        image.preserveAspect = false;   // 縦を潰して使うので、縦横比は保たない
        RectTransform r = image.rectTransform;
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);

        SpriteSequencePlayer player = go.GetComponent<SpriteSequencePlayer>();
        player.Finished += ReleaseSequence;
        return player;
    }

    void ReleaseSequence(SpriteSequencePlayer player)
    {
        player.gameObject.SetActive(false);
        sequencePool.Push(player);
    }

    SwipeEffectStyle CurrentStyle()
    {
        if (themeProvider != null && themeProvider.Current != null) return themeProvider.Current.SwipeEffect;
        return new SwipeEffectStyle();
    }

    void SpawnPetals(SwipeEffectStyle style, Vector2 origin, float sign)
    {
        SwipeEffectStyle defaults = new SwipeEffectStyle();
        int count = style.petalCount;
        if (count <= 0) return;

        Sprite sprite = style.petalSprite;
        if (sprite == null) sprite = PetalSprite.Get();

        float startSize = style.petalStartSize;
        if (startSize <= 0f) startSize = defaults.petalStartSize;
        float endSize = style.petalEndSize;
        if (endSize <= 0f) endSize = defaults.petalEndSize;

        for (int i = 0; i < count; i++)
        {
            Piece p = new Piece();
            p.wind = false;
            p.color = PickColor(style);
            p.startSize = startSize * Random.Range(0.7f, 1f);
            p.endSize = endSize * Random.Range(0.8f, 1.1f);
            p.seconds = RandomSeconds(style, defaults);
            p.delay = Random.Range(0f, 0.15f);
            p.spin = style.petalSpinDegrees * Random.Range(-1f, 1f);

            float travel = style.travel;
            if (travel <= 0f) travel = defaults.travel;
            float spread = style.spreadY;
            if (spread <= 0f) spread = defaults.spreadY;

            p.from = origin + new Vector2(sign * Random.Range(-40f, 40f), Random.Range(-spread, spread) * 0.4f);
            p.to = p.from + new Vector2(sign * travel * Random.Range(0.7f, 1.1f), Random.Range(-spread, spread));

            Begin(p, sprite, new Vector2(p.startSize, p.startSize), 1f);
        }
    }

    void SpawnWind(SwipeEffectStyle style, Vector2 origin, float sign)
    {
        SwipeEffectStyle defaults = new SwipeEffectStyle();
        int count = style.windCount;
        if (count <= 0) return;

        Sprite sprite = style.windSprite;
        if (sprite == null) sprite = WindStreakSprite.Get();

        float length = style.windLength;
        if (length <= 0f) length = defaults.windLength;
        float travel = style.travel;
        if (travel <= 0f) travel = defaults.travel;
        float spread = style.spreadY;
        if (spread <= 0f) spread = defaults.spreadY;

        for (int i = 0; i < count; i++)
        {
            Piece p = new Piece();
            p.wind = true;
            p.color = style.windColor;
            p.startSize = length;
            p.endSize = length;
            p.seconds = RandomSeconds(style, defaults) * 0.8f;
            p.delay = Random.Range(0f, 0.1f);
            p.spin = 0f;

            float y = Random.Range(-spread, spread) * 0.6f;
            p.from = origin + new Vector2(sign * Random.Range(-60f, 0f), y);
            p.to = p.from + new Vector2(sign * travel * 1.1f, y * 0.3f);

            Begin(p, sprite, new Vector2(length, 14f), sign);
        }
    }

    // 1つ出して、動かす対象に加える
    void Begin(Piece p, Sprite sprite, Vector2 size, float flipX)
    {
        Image image = TakeImage();
        image.sprite = sprite;
        image.color = new Color(p.color.r, p.color.g, p.color.b, 0f);
        image.rectTransform.sizeDelta = size;
        image.rectTransform.anchoredPosition = p.from;
        image.rectTransform.localScale = new Vector3(flipX, 1f, 1f);
        image.rectTransform.localRotation = Quaternion.identity;
        p.image = image;
        active.Add(p);
    }

    Color PickColor(SwipeEffectStyle style)
    {
        if (style.petalColors != null && style.petalColors.Length > 0)
        {
            return style.petalColors[Random.Range(0, style.petalColors.Length)];
        }
        return new Color(1f, 0.78f, 0.84f, 1f);   // 薄いピンク
    }

    float RandomSeconds(SwipeEffectStyle style, SwipeEffectStyle defaults)
    {
        float min = style.minSeconds;
        float max = style.maxSeconds;
        if (min <= 0f) min = defaults.minSeconds;
        if (max < min) max = min;
        return Random.Range(min, max);
    }

    void Update()
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            Piece p = active[i];
            p.elapsed += Time.unscaledDeltaTime;

            float t = (p.elapsed - p.delay) / p.seconds;
            if (t < 0f) continue;   // まだ出る前
            if (t >= 1f)
            {
                Release(p.image);
                active.RemoveAt(i);
                continue;
            }

            float eased = 1f - (1f - t) * (1f - t);   // 出だしは速く、だんだん遅く
            RectTransform r = p.image.rectTransform;
            r.anchoredPosition = Vector2.Lerp(p.from, p.to, eased);

            if (!p.wind)
            {
                float size = Mathf.Lerp(p.startSize, p.endSize, t);   // 進むほど大きくなる
                r.sizeDelta = new Vector2(size, size);
                r.localRotation = Quaternion.Euler(0f, 0f, p.spin * p.elapsed);
            }

            // 出だしですぐ見えて、後半でだんだん透明になる
            float fadeIn = Mathf.Clamp01(t / 0.1f);
            float fadeOut = 1f - Mathf.Clamp01((t - 0.5f) / 0.5f);
            Color c = p.color;
            c.a = p.color.a * fadeIn * fadeOut;
            p.image.color = c;
        }
    }

    Image TakeImage()
    {
        Image image;
        if (pool.Count > 0)
        {
            image = pool.Pop();
            image.gameObject.SetActive(true);
            return image;
        }

        GameObject go = new GameObject("SwipeFx", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(effectLayer, false);
        image = go.GetComponent<Image>();
        image.raycastTarget = false;
        RectTransform r = image.rectTransform;
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);
        return image;
    }

    void Release(Image image)
    {
        image.gameObject.SetActive(false);
        pool.Push(image);
    }
}
