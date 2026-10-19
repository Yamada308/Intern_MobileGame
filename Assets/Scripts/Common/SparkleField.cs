using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 枠の中に、きらめき(星や丸)を出し続ける担当。どの画面でも使える。付けたオブジェクトの範囲に出る。
/// ・Begin(スタイル) : スタイルに合わせて、きらめきを出し続ける
/// ・Burst(数)       : 中央から、一度だけ勢いよく散らす
/// ・Stop()          : 止めて、全部消す
/// 画像は、空なら内蔵の星と丸を使う。入れ替えたいときは Star Sprite / Dot Sprite に入れる。
/// ゲームの時間が止まっていても動く。
/// </summary>
public class SparkleField : MonoBehaviour
{
    [Header("画像(空なら、内蔵の星と丸を使う)")]
    [SerializeField] Sprite starSprite;
    [SerializeField] Sprite dotSprite;

    class Spark
    {
        public RectTransform rect;
        public Image image;
        public bool active;
        public bool loop;        // 終わったら出し直すか(Burst のきらめきは出し直さない)
        public float age;
        public float life;
        public float size;
        public float rotation;
        public float spin;
        public float drag;
        public Vector2 position;
        public Vector2 velocity;
        public Color color;
    }

    readonly List<Spark> sparks = new List<Spark>();
    RectTransform area;
    SparkleStyle style;

    static Sprite builtInStar;
    static Sprite builtInDot;

    void Awake()
    {
        area = (RectTransform)transform;
    }

    /// スタイルに合わせて、きらめきを出し続ける(前の分は消える)
    public void Begin(SparkleStyle newStyle)
    {
        HideAll();
        style = newStyle;
        if (style == null) return;

        for (int i = 0; i < style.count; i++)
        {
            Spark s = Acquire();
            Spawn(s, true, true, false);
        }
    }

    /// 中央から、一度だけ勢いよく散らす
    public void Burst(int amount)
    {
        if (style == null) return;

        for (int i = 0; i < amount; i++)
        {
            Spark s = Acquire();
            Spawn(s, false, false, true);
        }
    }

    /// 止めて、全部消す
    public void Stop()
    {
        style = null;
        HideAll();
    }

    void HideAll()
    {
        for (int i = 0; i < sparks.Count; i++)
        {
            sparks[i].active = false;
            sparks[i].image.enabled = false;
        }
    }

    void Update()
    {
        if (style == null) return;

        float dt = Time.unscaledDeltaTime;
        for (int i = 0; i < sparks.Count; i++)
        {
            Spark s = sparks[i];
            if (!s.active) continue;

            s.age += dt;
            if (s.age >= s.life)
            {
                if (s.loop)
                {
                    Spawn(s, true, false, false);
                }
                else
                {
                    s.active = false;
                    s.image.enabled = false;
                }
                continue;
            }

            float t = s.age / s.life;
            float fade = Mathf.Sin(t * Mathf.PI);                                    // 出て、光って、消える
            float twinkle = 0.75f + 0.25f * Mathf.Sin(s.age * 12f + s.rotation);     // ちかちかする

            s.position += s.velocity * dt;
            s.velocity *= Mathf.Max(0f, 1f - s.drag * dt);
            s.rotation += s.spin * dt;

            float scale = s.size * (0.3f + 0.7f * fade) * twinkle;
            s.rect.anchoredPosition = s.position;
            s.rect.sizeDelta = new Vector2(scale, scale);
            s.rect.localRotation = Quaternion.Euler(0f, 0f, s.rotation);

            Color c = s.color;
            c.a = s.color.a * fade;
            s.image.color = c;
        }
    }

    // きらめきを1つ、新しく出す
    void Spawn(Spark s, bool loop, bool randomAge, bool burst)
    {
        s.active = true;
        s.loop = loop;
        s.life = Random.Range(style.lifeMin, style.lifeMax);
        s.age = 0f;
        if (randomAge) s.age = Random.Range(0f, s.life);

        s.size = Random.Range(style.sizeMin, style.sizeMax);
        s.rotation = Random.Range(0f, 90f);
        s.spin = Random.Range(-40f, 40f);
        s.color = Color.Lerp(style.color, style.colorB, Random.value);

        Rect rect = area.rect;
        if (burst)
        {
            // 中央から、まわりに飛ぶ(だんだん遅くなる)
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(250f, 700f);
            s.position = rect.center;
            s.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
            s.drag = 2.5f;
        }
        else
        {
            s.position = new Vector2(Random.Range(rect.xMin, rect.xMax), Random.Range(rect.yMin, rect.yMax));
            s.velocity = new Vector2(0f, style.rise * Random.Range(0.5f, 1.2f));
            s.drag = 0f;
        }

        s.image.sprite = PickSprite();
        s.image.enabled = true;
    }

    Sprite PickSprite()
    {
        // 画像が指定されていれば、その中からランダムで選ぶ
        Sprite chosen = PickFromStyle();
        if (chosen != null) return chosen;

        if (style.useDot)
        {
            if (dotSprite != null) return dotSprite;
            if (builtInDot == null) builtInDot = BuildSprite(false);
            return builtInDot;
        }

        if (starSprite != null) return starSprite;
        if (builtInStar == null) builtInStar = BuildSprite(true);
        return builtInStar;
    }

    // スタイルで指定された画像から、ランダムに1つ選ぶ(指定がなければ null)
    Sprite PickFromStyle()
    {
        if (style.sprites == null || style.sprites.Length == 0) return null;

        int start = Random.Range(0, style.sprites.Length);
        for (int i = 0; i < style.sprites.Length; i++)
        {
            Sprite s = style.sprites[(start + i) % style.sprites.Length];
            if (s != null) return s;
        }
        return null;
    }

    // 使っていないきらめきを返す(なければ作る)
    Spark Acquire()
    {
        for (int i = 0; i < sparks.Count; i++)
        {
            if (!sparks[i].active) return sparks[i];
        }

        GameObject go = new GameObject("Spark" + sparks.Count, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);

        Spark s = new Spark();
        s.rect = go.GetComponent<RectTransform>();
        s.rect.anchorMin = new Vector2(0.5f, 0.5f);
        s.rect.anchorMax = new Vector2(0.5f, 0.5f);
        s.rect.pivot = new Vector2(0.5f, 0.5f);
        s.image = go.GetComponent<Image>();
        s.image.raycastTarget = false;
        sparks.Add(s);
        return s;
    }

    // 内蔵の画像を作る(星 = 四方に伸びる光、丸 = やわらかい丸)
    static Sprite BuildSprite(bool star)
    {
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = Mathf.Abs((x - half) / half);
                float ny = Mathf.Abs((y - half) / half);
                float r = Mathf.Sqrt(nx * nx + ny * ny);

                float alpha = 0f;
                if (star)
                {
                    float d = Mathf.Sqrt(nx) + Mathf.Sqrt(ny);   // 四方に尖った形
                    alpha = Mathf.Pow(Mathf.Clamp01(1f - d), 1.5f);
                    alpha += Mathf.Clamp01(1f - r * 2.2f) * 0.6f;   // 中心のにじみ
                }
                else
                {
                    alpha = Mathf.Pow(Mathf.Clamp01(1f - r), 1.5f);
                }

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(alpha)));
            }
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }
}
