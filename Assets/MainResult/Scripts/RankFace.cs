using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ランクを「画像」で見せる担当(回転させたい画像のオブジェクトに付ける)。
/// ランクの文字を渡されたら、登録された画像に差し替えて表示する。画像を替えたいときは、Inspector の Sprites を差し替えるだけ。
/// 画像が登録されていないランクは、Fallback Text があればその文字で見せる。
/// 回転や動きは担当しない(RankSpinner の仕事)。
/// </summary>
public class RankFace : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] RankSpriteEntry[] sprites;

    [Header("画像がないランクの代わり(任意)")]
    [SerializeField] TMP_Text fallbackText;
    [SerializeField] string fallbackFormat = "{0}";

    public void Show(string rank)
    {
        Sprite sprite = FindSprite(rank);
        if (sprite != null && image != null)
        {
            image.sprite = sprite;
            image.enabled = true;
            if (fallbackText != null) fallbackText.enabled = false;
            return;
        }

        if (image != null) image.enabled = false;
        if (fallbackText != null)
        {
            fallbackText.text = fallbackFormat.Replace("{0}", rank);
            fallbackText.enabled = true;
        }
    }

    // 何も見せない状態にする
    public void Clear()
    {
        if (image != null) image.enabled = false;
        if (fallbackText != null) fallbackText.enabled = false;
    }

    Sprite FindSprite(string rank)
    {
        if (sprites == null) return null;
        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] != null && sprites[i].rank == rank) return sprites[i].sprite;
        }
        return null;
    }
}
