using UnityEngine;

/// <summary>
/// 波紋用の「ふちがやわらかい白い丸」の画像を、プログラムで作って渡すだけの担当。
/// 画像ファイルは要らない。一度作ったものは使い回す。
/// </summary>
public static class RippleSprite
{
    static Sprite cached;

    public static Sprite Get()
    {
        if (cached != null)
        {
            return cached;
        }

        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        tex.hideFlags = HideFlags.HideAndDontSave;

        float radius = size * 0.5f;
        Color32[] pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - radius) / radius;
                float dy = (y + 0.5f - radius) / radius;
                float d = Mathf.Sqrt(dx * dx + dy * dy);

                float alpha = 1f;
                if (d >= 1f)
                {
                    alpha = 0f;
                }
                else if (d > 0.75f)
                {
                    alpha = Mathf.InverseLerp(1f, 0.75f, d);   // ふちに向かってやわらかく透明になる
                }
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();

        cached = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        cached.hideFlags = HideFlags.HideAndDontSave;
        return cached;
    }
}
