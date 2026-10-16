using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 大小の傘が横一列に並んで、上から下へ回りながら波のように流れて、通った跡が新しい画面になる、見た目の担当。
/// いつ呼ぶか、シーンをどう読むかは知らない(SceneTransition の仕事)。
/// ・Show(画像) : 撮っておいた「元の画面」を全面に出す(見た目は変わらない)
/// ・Play()     : 傘の波を流す。通った跡の元の画面を消していく(元の画面の描画は TrailScreen)
/// ・Hide()     : 片付ける
/// 傘ごとの位置・大きさ・前後のずれ・回り方は、下の Specs で決める。
/// 注意: 傘の横幅(位置±大きさ÷2)は、隣どうし十分に重ねて、画面の左端から右端まで隙間なくつなぐこと。
/// 前後のずれ(yOffset)が大きいと、重なりが細くなって、くびれ(隙間)が見える。傘を大きく、ずれを小さくすると消える。
/// </summary>
public class UmbrellaSweep : MonoBehaviour
{
    const float Duration = 2.4f;   // 波が上から下まで通り抜ける時間(秒)

    // 1本の傘の設定
    class Spec
    {
        public float x;          // 横の位置(画面の幅に対する割合。0 = 左端、1 = 右端)
        public float size;       // 直径(画面の幅に対する割合)
        public float yOffset;    // 波の先頭からのずれ(画面の幅に対する割合。プラス = 遅れる、マイナス = 先に行く)
        public float rotations;  // 流れる間の回転数(マイナスで逆回り)

        public Spec(float x, float size, float yOffset, float rotations)
        {
            this.x = x;
            this.size = size;
            this.yOffset = yOffset;
            this.rotations = rotations;
        }
    }

    // 1列ぶんの傘(先頭の列は、これで左端から右端まで隙間なくつなぐ)。描く順は、あとの傘ほど手前
    static readonly Spec[] Pattern = new Spec[]
    {
        new Spec(0.50f, 0.41f, -0.05f,  2.0f),   // 大
        new Spec(0.86f, 0.46f, -0.02f, -2.0f),   // 大
        new Spec(0.10f, 0.43f, -0.03f, -2.0f),   // 大
        new Spec(0.68f, 0.34f,  0.03f,  2.5f),   // 中
        new Spec(0.30f, 0.31f,  0.04f,  2.5f),   // 中
        new Spec(0.97f, 0.29f,  0.05f, -3.0f),   // 小
    };

    const int RowCount = 3;                                          // 何列の波を続けて流すか
    const float RowGap = 0.4f;                                       // 列と列の間隔(画面の幅に対する割合)
    static readonly float[] RowScale = { 1f, 1.1f, 1.2f };           // 列ごとの傘の大きさの倍率(1 以上にして、隣と必ず重ねる)

    // 全部の傘(列ごとに、左右を反転して、回る向きも変えて、変化をつける)
    static readonly Spec[] Specs = BuildSpecs();

    static Spec[] BuildSpecs()
    {
        Spec[] all = new Spec[Pattern.Length * RowCount];
        int n = 0;
        for (int row = 0; row < RowCount; row++)
        {
            for (int i = 0; i < Pattern.Length; i++)
            {
                Spec p = Pattern[i];

                float x = p.x;
                float rotations = p.rotations;
                if (row % 2 == 1)
                {
                    x = 1f - p.x;
                    rotations = -p.rotations;
                }

                all[n] = new Spec(x, p.size * RowScale[row], p.yOffset + row * RowGap, rotations);
                n++;
            }
        }
        return all;
    }

    TrailScreen trail;
    RectTransform[] umbrellaRects;
    Image[] umbrellaImages;
    readonly List<Sprite> pool = new List<Sprite>();   // 使える傘の画像(傘ごとに、この中からランダムで選ぶ)

    float width;
    float height;
    float startMargin;   // 波が、画面の上の外から始まるための余白
    float endMargin;     // 波が、画面の下の外で終わるための余白

    /// 専用の Canvas ごと作る
    public static UmbrellaSweep Create(Transform parent, Sprite[] umbrellaSprites)
    {
        GameObject go = new GameObject("UmbrellaSweep", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(parent, false);

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        UmbrellaSweep sweep = go.AddComponent<UmbrellaSweep>();
        sweep.Build(umbrellaSprites);
        go.SetActive(false);
        return sweep;
    }

    void Build(Sprite[] sprites)
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] != null) pool.Add(sprites[i]);
        }

        // 遷移中のタップを止める、透明な全面
        GameObject blocker = new GameObject("Blocker", typeof(RectTransform), typeof(Image));
        blocker.transform.SetParent(transform, false);
        Stretch(blocker.GetComponent<RectTransform>());
        Image blockerImage = blocker.GetComponent<Image>();
        blockerImage.color = new Color(0f, 0f, 0f, 0f);
        blockerImage.raycastTarget = true;

        // 元の画面
        GameObject old = new GameObject("OldScreen", typeof(RectTransform), typeof(TrailScreen));
        old.transform.SetParent(transform, false);
        Stretch(old.GetComponent<RectTransform>());
        trail = old.GetComponent<TrailScreen>();

        // 傘
        umbrellaRects = new RectTransform[Specs.Length];
        umbrellaImages = new Image[Specs.Length];
        for (int i = 0; i < Specs.Length; i++)
        {
            GameObject umbrella = new GameObject("Umbrella" + i, typeof(RectTransform), typeof(Image));
            umbrella.transform.SetParent(transform, false);

            RectTransform rt = umbrella.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
            umbrellaRects[i] = rt;

            Image image = umbrella.GetComponent<Image>();
            image.raycastTarget = false;
            umbrellaImages[i] = image;
        }
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    /// 元の画面を全面に出す。傘の波は画面の上の外で待つ
    public void Show(Texture2D snapshot)
    {
        gameObject.SetActive(true);
        Canvas.ForceUpdateCanvases();

        trail.SetTexture(snapshot);
        PickSprites();
        Measure();
        Apply(0f);
    }

    // 傘ごとに、画像をランダムで選ぶ(遷移のたびに選び直す)
    void PickSprites()
    {
        for (int i = 0; i < umbrellaImages.Length; i++)
        {
            umbrellaImages[i].sprite = pool[Random.Range(0, pool.Count)];
        }
    }

    /// 傘の波を流す。すべての傘が通り抜けたら戻る
    public IEnumerator Play()
    {
        Measure();

        float time = 0f;
        while (time < Duration)
        {
            time += Time.unscaledDeltaTime;
            Apply(Mathf.Clamp01(time / Duration));
            yield return null;
        }
        Apply(1f);
    }

    public void Hide()
    {
        trail.SetTexture(null);
        gameObject.SetActive(false);
    }

    void Measure()
    {
        Rect rect = ((RectTransform)transform).rect;
        width = rect.width;
        height = rect.height;

        startMargin = 0f;
        endMargin = 0f;
        for (int i = 0; i < Specs.Length; i++)
        {
            float diameter = width * Specs[i].size;
            umbrellaRects[i].sizeDelta = new Vector2(diameter, diameter);

            // どの傘も、始めは画面の上の外、終わりは下の外にいられる余白
            float radius = diameter * 0.5f;
            float need = radius - Specs[i].yOffset * width;
            if (need > startMargin) startMargin = need;
            need = radius + Specs[i].yOffset * width;
            if (need > endMargin) endMargin = need;
        }
    }

    // t: 0(波は画面の上の外) → 1(波は画面の下の外)
    void Apply(float t)
    {
        trail.ClearStrips();

        float front = Mathf.Lerp(height + startMargin, -endMargin, t);   // 波の先頭の高さ(画面の下端から)

        for (int i = 0; i < Specs.Length; i++)
        {
            Spec spec = Specs[i];
            float radius = width * spec.size * 0.5f;
            float centerX = width * spec.x;
            float centerY = front + spec.yOffset * width;

            umbrellaRects[i].anchoredPosition = new Vector2(centerX, centerY);
            umbrellaRects[i].localRotation = Quaternion.Euler(0f, 0f, -360f * spec.rotations * t);

            // 傘が通った範囲(横幅 = 傘の直径、傘の中心より上)を消す
            trail.AddStrip(centerX - radius, centerX + radius, centerY);
        }

        trail.Apply();
    }
}
