using UnityEngine;

/// <summary>
/// 仮の花びら(5枚の丸い花)の絵を、プログラムで1枚だけ作って使い回す部品。
/// 本物の画像が入ったら使われない。色は Image の Color で付ける(絵は白)。
/// </summary>
public static class PetalSprite
{
    static Sprite cached;

    public static Sprite Get()
    {
        if (cached != null) return cached;

        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float alpha = 0f;
                // 5枚の花びら(丸)
                for (int k = 0; k < 5; k++)
                {
                    float angle = (k * 72f + 90f) * Mathf.Deg2Rad;
                    Vector2 c = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 17f;
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c);
                    alpha = Mathf.Max(alpha, Mathf.Clamp01(13.5f - d));
                }
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();

        cached = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        return cached;
    }
}
