using UnityEngine;

/// <summary>
/// 倍率の画像(MultiplierView)を、今のテーマに合わせて差し替える担当(MultiplierView と同じオブジェクトに付ける)。
/// テーマに登録がなければ、シーンに置いたときの画像に戻る。
/// </summary>
[RequireComponent(typeof(MultiplierView))]
public class ThemedMultiplier : MonoBehaviour
{
    [SerializeField] ChatThemeProvider themeProvider;   // 空なら、シーンから自動で探す

    MultiplierView view;
    MultiplierSpriteEntry[] defaultSprites;

    void Awake()
    {
        view = GetComponent<MultiplierView>();
        defaultSprites = view.Sprites;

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
        MultiplierSpriteEntry[] entries = defaultSprites;

        ChatTheme theme = themeProvider.Current;
        if (theme != null)
        {
            MultiplierSpriteEntry[] fromTheme = theme.MultiplierSprites;
            if (fromTheme != null && fromTheme.Length > 0) entries = fromTheme;
        }

        view.SetSprites(entries);
    }
}
