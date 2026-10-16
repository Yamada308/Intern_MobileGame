using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 撮っておいた「元の画面」を描く部品。ただし、縦の帯(ストリップ)で指定された部分は、上から切り取って消す。
/// 帯 = 「この横幅の範囲は、この高さより上を消す」。傘が通った跡を、そのまま帯として渡す。
/// 何の帯かは知らない(UmbrellaSweep が渡す)。帯が重なったところは、いちばん低い切れ目に合わせる。
/// 元の画面は、縦に細く区切った RawImage(普通の画像部品)を並べて描く。
/// </summary>
public class TrailScreen : MonoBehaviour
{
    struct Strip
    {
        public float xMin;
        public float xMax;
        public float cutY;   // 画面の下端からの高さ。これより上を消す
    }

    RectTransform self;
    Texture texture;
    readonly List<RawImage> pieces = new List<RawImage>();
    readonly List<Strip> strips = new List<Strip>();
    readonly List<float> edges = new List<float>();

    void Awake()
    {
        self = (RectTransform)transform;
    }

    /// 元の画面の画像を渡す
    public void SetTexture(Texture value)
    {
        texture = value;
        for (int i = 0; i < pieces.Count; i++)
        {
            pieces[i].texture = texture;
        }
        if (texture == null) HideFrom(0);
    }

    /// 帯をすべて消す(元の画面が、全面に見える)
    public void ClearStrips()
    {
        strips.Clear();
    }

    /// 帯を足す。xMin〜xMax は、画面の左端からの横位置。cutY は、画面の下端からの高さ
    public void AddStrip(float xMin, float xMax, float cutY)
    {
        Strip s = new Strip();
        s.xMin = xMin;
        s.xMax = xMax;
        s.cutY = cutY;
        strips.Add(s);
    }

    /// 帯の変更を、見た目に反映する
    public void Apply()
    {
        if (texture == null) return;

        Rect rect = self.rect;
        float width = rect.width;
        float height = rect.height;
        if (width <= 0f || height <= 0f)
        {
            HideFrom(0);
            return;
        }

        // 横方向の区切り位置(帯の端)を集めて、並べる
        edges.Clear();
        edges.Add(0f);
        edges.Add(width);
        for (int i = 0; i < strips.Count; i++)
        {
            edges.Add(Mathf.Clamp(strips[i].xMin, 0f, width));
            edges.Add(Mathf.Clamp(strips[i].xMax, 0f, width));
        }
        edges.Sort();

        int used = 0;
        for (int e = 0; e + 1 < edges.Count; e++)
        {
            float a = edges[e];
            float b = edges[e + 1];
            if (b - a < 0.01f) continue;

            // この区間に残る高さ(帯に入っていれば、いちばん低い切れ目まで)
            float mid = (a + b) * 0.5f;
            float remain = height;
            for (int i = 0; i < strips.Count; i++)
            {
                if (mid < strips[i].xMin || mid > strips[i].xMax) continue;
                float cut = Mathf.Clamp(strips[i].cutY, 0f, height);
                if (cut < remain) remain = cut;
            }
            if (remain < 0.5f) continue;

            RawImage piece = GetPiece(used);
            used++;

            RectTransform rt = piece.rectTransform;
            rt.anchoredPosition = new Vector2(a, 0f);
            rt.sizeDelta = new Vector2(b - a, remain);
            piece.uvRect = new Rect(a / width, 0f, (b - a) / width, remain / height);
            piece.gameObject.SetActive(true);
        }

        HideFrom(used);
    }

    // used 番目以降を隠す
    void HideFrom(int used)
    {
        for (int i = used; i < pieces.Count; i++)
        {
            pieces[i].gameObject.SetActive(false);
        }
    }

    // 区切りごとの画像部品を返す(足りなければ作る)
    RawImage GetPiece(int index)
    {
        while (pieces.Count <= index)
        {
            GameObject go = new GameObject("Piece" + pieces.Count, typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(transform, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.pivot = Vector2.zero;

            RawImage image = go.GetComponent<RawImage>();
            image.raycastTarget = false;
            image.texture = texture;
            pieces.Add(image);
        }
        return pieces[index];
    }
}
