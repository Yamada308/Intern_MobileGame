using UnityEngine;

/// <summary>
/// 拍の瞬間に、付けた UI を一瞬だけ縮ませて、元の大きさへ戻す担当(縮ませたい UI に付ける)。
/// 縮み方(量・時間・何拍ごとか)は、今のテーマ(ChatTheme.Beat)が決める。ここは拍に合わせて動かすだけ。
/// テーマがなければ(Theme Provider が空・テーマが空)、何もしない。
/// Weight で、この UI だけ縮みを強く・弱くできる(1 = テーマの量どおり)。
/// 注意: 同じ UI の大きさを、ほかの部品(IdleMotion など)も動かしていると、ぶつかる。
/// </summary>
public class BeatPulse : MonoBehaviour
{
    [SerializeField] BeatClock clock;
    [SerializeField] ChatThemeProvider themeProvider;   // 空なら、シーンから自動で探す
    [SerializeField, Range(0f, 2f)] float weight = 1f;

    RectTransform rect;
    Vector3 baseScale;
    float elapsed;
    float shrink;
    float seconds;
    bool playing;

    void Awake()
    {
        rect = (RectTransform)transform;
        baseScale = rect.localScale;

        if (themeProvider == null) themeProvider = FindFirstObjectByType<ChatThemeProvider>();
    }

    void OnEnable()
    {
        if (clock != null) clock.BeatPassed += OnBeat;
    }

    void OnDisable()
    {
        if (clock != null) clock.BeatPassed -= OnBeat;
        rect.localScale = baseScale;
        playing = false;
    }

    void OnBeat(int beat)
    {
        if (themeProvider == null || themeProvider.Current == null) return;

        BeatStyle style = themeProvider.Current.Beat;
        if (style == null || !style.pulse) return;
        if (style.pulseEveryBeats > 1 && beat % style.pulseEveryBeats != 0) return;

        shrink = style.pulseShrink * weight;
        seconds = Mathf.Max(0.01f, style.pulseSeconds);
        elapsed = 0f;
        playing = true;
    }

    void Update()
    {
        if (!playing) return;

        elapsed += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(elapsed / seconds);
        float eased = 1f - (1f - t) * (1f - t);      // 最初は速く戻って、最後はゆっくり
        float scale = 1f - shrink * (1f - eased);
        rect.localScale = baseScale * scale;

        if (t >= 1f)
        {
            rect.localScale = baseScale;
            playing = false;
        }
    }
}
