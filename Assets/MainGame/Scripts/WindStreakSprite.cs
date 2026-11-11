using UnityEngine;

/// <summary>
/// 仮の風の筋(右へ向かって太くなって、先は丸く消える帯)の絵を、プログラムで1枚だけ作って使い回す部品。
/// 本物の画像が入ったら使われない。右向きの絵なので、左へ流すときは裏返して使う。
/// </summary>
public static class WindStreakSprite
{
    static Sprite cached;

    public static Sprite Get()
    {
        if (cached != null) return cached;

        const int width = 128;
        const int height = 16;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
        {
            float v = Mathf.Abs((y + 0.5f) / height - 0.5f) * 2f;   // 中心 0、端 1
            for (int x = 0; x < width; x++)
            {
                float u = (x + 0.5f) / width;                        // 左 0、右 1
                float alpha = Mathf.Clamp01(u * 1.4f) * (1f - v * v);   // 左は透明から始まり、右へ濃くなる
                if (u > 0.9f) alpha *= (1f - u) / 0.1f;              // 右端は消える
                pixels[y * width + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();

        cached = Sprite.Create(tex, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        return cached;
    }
}
