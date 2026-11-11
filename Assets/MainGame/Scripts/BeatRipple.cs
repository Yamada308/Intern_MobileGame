using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 拍の瞬間に、中心から広がって消える波紋を出す担当(波紋を出したい場所に、空のオブジェクトとして置く)。
/// 画像・色・大きさ・時間・何拍ごとかは、今のテーマ(ChatTheme.Beat)が決める。画像が空なら出さない。
/// 波紋は、使い回し(あらかじめ作っておいた Image)で出す。UI の奥に出したいので、Hierarchy では、ほかの UI より上(奥)に置く。
/// </summary>
public class BeatRipple : MonoBehaviour
{
    [SerializeField] BeatClock clock;
    [SerializeField] ChatThemeProvider themeProvider;   // 空なら、シーンから自動で探す
    [SerializeField] int poolSize = 6;                  // 同時に出せる波紋の数

    class Ripple
    {
        public Image image;
        public RectTransform rect;
        public float elapsed;
        public float seconds;
        public float startScale;
        public float endScale;
        public float alpha;
        public bool active;
    }

    Ripple[] pool;
    int next;

    void Awake()
    {
        if (themeProvider == null) themeProvider = FindFirstObjectByType<ChatThemeProvider>();

        pool = new Ripple[Mathf.Max(1, poolSize)];
        for (int i = 0; i < pool.Length; i++)
        {
            GameObject go = new GameObject("Ripple" + i, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);

            Ripple r = new Ripple();
            r.rect = go.GetComponent<RectTransform>();
            r.rect.anchorMin = new Vector2(0.5f, 0.5f);
            r.rect.anchorMax = new Vector2(0.5f, 0.5f);
            r.rect.pivot = new Vector2(0.5f, 0.5f);
            r.rect.anchoredPosition = Vector2.zero;
            r.image = go.GetComponent<Image>();
            r.image.raycastTarget = false;
            go.SetActive(false);
            pool[i] = r;
        }
    }

    void OnEnable()
    {
        if (clock != null) clock.BeatPassed += OnBeat;
    }

    void OnDisable()
    {
        if (clock != null) clock.BeatPassed -= OnBeat;
    }

    void OnBeat(int beat)
    {
        if (themeProvider == null || themeProvider.Current == null) return;

        BeatStyle style = themeProvider.Current.Beat;
        if (style == null || style.rippleSprite == null) return;
        if (style.rippleEveryBeats > 1 && beat % style.rippleEveryBeats != 0) return;

        Ripple r = pool[next];
        next = (next + 1) % pool.Length;

        r.image.sprite = style.rippleSprite;
        r.image.color = style.rippleColor;
        r.rect.sizeDelta = new Vector2(style.rippleSize, style.rippleSize);
        r.startScale = style.rippleStartScale;
        r.endScale = style.rippleEndScale;
        r.seconds = Mathf.Max(0.01f, style.rippleSeconds);
        r.alpha = style.rippleColor.a;
        r.elapsed = 0f;
        r.active = true;
        r.rect.localScale = new Vector3(r.startScale, r.startScale, 1f);
        r.image.gameObject.SetActive(true);
    }

    void Update()
    {
        for (int i = 0; i < pool.Length; i++)
        {
            Ripple r = pool[i];
            if (!r.active) continue;

            r.elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(r.elapsed / r.seconds);
            float eased = 1f - (1f - t) * (1f - t);    // 最初は速く広がって、だんだんゆっくり
            float scale = Mathf.Lerp(r.startScale, r.endScale, eased);
            r.rect.localScale = new Vector3(scale, scale, 1f);

            Color c = r.image.color;
            c.a = r.alpha * (1f - t);
            r.image.color = c;

            if (t >= 1f)
            {
                r.active = false;
                r.image.gameObject.SetActive(false);
            }
        }
    }
}
