using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 画面のパーツの Image を、今のテーマに合わせて差し替える担当(差し替えたい Image に付ける)。
/// どのスロットかを選ぶだけ。テーマの中身や、どのテーマを使うかは知らない。
/// テーマに、そのスロットの登録がなければ、シーンに置いたときの見た目に戻る。
/// Image Type(Sliced など)は変えないので、Image 側で決めておく。
/// </summary>
[RequireComponent(typeof(Image))]
public class ThemedImage : MonoBehaviour
{
    [SerializeField] ThemeSlot slot;
    [SerializeField] ChatThemeProvider themeProvider;   // 空なら、シーンから自動で探す

    Image image;
    Sprite defaultSprite;
    Color defaultColor;

    void Awake()
    {
        image = GetComponent<Image>();
        defaultSprite = image.sprite;
        defaultColor = image.color;

        if (themeProvider == null)
        {
            themeProvider = FindFirstObjectByType<ChatThemeProvider>();
        }
    }

    void OnEnable()
    {
        if (themeProvider == null) return;
        themeProvider.Changed += Apply;
        Apply();
    }

    void OnDisable()
    {
        if (themeProvider == null) return;
        themeProvider.Changed -= Apply;
    }

    void Apply()
    {
        // まず元の見た目に戻してから、テーマの指定を重ねる
        image.sprite = defaultSprite;
        image.color = defaultColor;

        ChatTheme theme = themeProvider.Current;
        if (theme == null) return;

        SlotStyle style;
        if (!theme.TryGetSlot(slot, out style)) return;

        if (style.sprite != null)
        {
            image.sprite = style.sprite;
        }
        if (style.overrideColor)
        {
            image.color = style.color;
        }
    }
}
