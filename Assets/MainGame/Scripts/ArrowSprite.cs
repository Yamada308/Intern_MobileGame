using UnityEngine;

/// <summary>
/// 矢印の画像がまだないときの、仮の三角形(右向き)をコードで作って返す担当。
/// 本物の画像ができたら、BeatStyle の Gauge Arrow Sprite に入れれば、これは使われなくなる。
/// </summary>
public static class ArrowSprite
{
    static Sprite cached;

    public static Sprite Get()
    {
        if (cached != null) return cached;

        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color32 clear = new Color32(255, 255, 255, 0);
        Color32 white = new Color32(255, 255, 255, 255);
        for (int y = 0; y < size; y++)
        {
            // 縦の中心からの距離で、三角形の横幅を決める(左が広く、右の先に向かって細くなる)
            float fromCenter = Mathf.Abs(y - (size - 1) * 0.5f) / ((size - 1) * 0.5f);   // 0(中心)〜1(上下の端)
            int limit = Mathf.RoundToInt((1f - fromCenter) * (size - 1));
            for (int x = 0; x < size; x++)
            {
                if (x <= limit) tex.SetPixel(x, y, white);
                else tex.SetPixel(x, y, clear);
            }
        }
        tex.Apply();

        cached = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        return cached;
    }
}
