using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 色を反映するだけ担当: 背景Imageと強調色の対象に色を塗る
public class RankThemeView : MonoBehaviour
{
    [SerializeField] Image backgroundImage;
    [SerializeField] Graphic[] accentGraphics; // 帯やバッジなどのImage/TMP

    public void Apply(string rank, RankSettings settings)
    {
        Color background;
        Color accent;
        if (!RankThemePicker.TryGet(rank, settings, out background, out accent))
        {
            return;
        }

        if (backgroundImage != null)
        {
            backgroundImage.color = background;
        }
        for (int i = 0; i < accentGraphics.Length; i++)
        {
            if (accentGraphics[i] != null)
            {
                accentGraphics[i].color = accent;
            }
        }
    }
}
