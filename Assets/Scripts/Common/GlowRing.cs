using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 光る輪を、ゆっくり明るさと大きさを変えながら出し続ける担当。どの画面でも使える。
/// 輪にしたい Image のオブジェクトに付ける(大きさと位置は、そのオブジェクトで決める)。
/// Image の Sprite が空なら、内蔵のやわらかい輪を使う。輪の画像を指定したいときは、Image の Sprite に入れる。
/// ・Begin(色, 大きさの倍率, 脈打つ幅, 1回の秒数) : 光らせ始める(ゆっくり現れる)
/// ・Stop()                                        : 消す
/// ゲームの時間が止まっていても動く。
/// </summary>
[RequireComponent(typeof(Image))]
public class GlowRing : MonoBehaviour
{
    const float FadeInSeconds = 0.5f;

    Image image;
    RectTransform rect;
    Vector3 baseScale = Vector3.one;
    bool scaleSaved;

    bool running;
    float time;
    Color color;
    float scaleMultiplier;
    float pulse;
    float seconds;

    static Sprite builtIn;

    void Awake()
    {
        Init();
        image.enabled = false;
    }

    void Init()
    {
        if (image != null) return;
        image = GetComponent<Image>();
        rect = (RectTransform)transform;
        image.raycastTarget = false;
    }

    /// 光らせ始める。pulseAmount は、大きさの増え幅(0.05 で 5%)
    public void Begin(Color ringColor, float scale, float pulseAmount, float pulseSeconds)
    {
        Init();

        if (!scaleSaved)
        {
            baseScale = rect.localScale;
            scaleSaved = true;
        }

        if (image.sprite == null) image.sprite = BuiltInRing();

        color = ringColor;
        scaleMultiplier = scale;
        pulse = pulseAmount;
        seconds = Mathf.Max(0.01f, pulseSeconds);

        time = 0f;
        running = true;
        image.enabled = true;
        Apply();
    }

    /// 消す
    public void Stop()
    {
        Init();
        running = false;
        image.enabled = false;
        if (scaleSaved) rect.localScale = baseScale;
    }

    void Update()
    {
        if (!running) return;

        time += Time.unscaledDeltaTime;
        Apply();
    }

    void Apply()
    {
        float wave = 0.5f + 0.5f * Mathf.Sin(time / seconds * Mathf.PI * 2f);   // 0〜1 をゆっくり往復
        float fadeIn = Mathf.Clamp01(time / FadeInSeconds);

        Color c = color;
        c.a = color.a * Mathf.Lerp(0.45f, 1f, wave) * fadeIn;
        image.color = c;

        float scale = scaleMultiplier * (1f + (wave - 0.5f) * 2f * pulse);
        rect.localScale = baseScale * scale;
    }

    // 内蔵の輪(中心が透明で、少し内側がいちばん明るい、やわらかい輪)
    static Sprite BuiltInRing()
    {
        if (builtIn != null) return builtIn;

        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x - half) / half;
                float ny = (y - half) / half;
                float r = Mathf.Sqrt(nx * nx + ny * ny);

                // 半径 0.8 あたりがいちばん明るく、内側と外側へなめらかに消える
                float d = (r - 0.8f) / 0.14f;
                float alpha = Mathf.Exp(-d * d);
                if (r > 1f) alpha = 0f;

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(alpha)));
            }
        }
        tex.Apply();

        builtIn = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        return builtIn;
    }
}
