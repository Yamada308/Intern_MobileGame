using UnityEngine;

/// <summary>数字の画像を、テーマのどの組から取るか</summary>
public enum DigitSlot
{
    Score,   // スコア(収益)
    Combo,   // コンボ数
}

/// <summary>
/// 数字の画像(SpriteNumber)を、今のテーマに合わせて差し替える担当(SpriteNumber と同じオブジェクトに付ける)。
/// どの組かを選ぶだけ。テーマの中身や、どのテーマを使うかは知らない。
/// テーマに登録がなければ、シーンに置いたときの画像に戻る。
/// </summary>
[RequireComponent(typeof(SpriteNumber))]
public class ThemedDigits : MonoBehaviour
{
    [SerializeField] DigitSlot slot;
    [SerializeField] ChatThemeProvider themeProvider;   // 空なら、シーンから自動で探す

    SpriteNumber number;
    DigitSet defaultSet;

    void Awake()
    {
        number = GetComponent<SpriteNumber>();
        defaultSet = number.Digits;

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
        DigitSet set = defaultSet;

        ChatTheme theme = themeProvider.Current;
        if (theme != null)
        {
            DigitSet fromTheme = theme.ScoreDigits;
            if (slot == DigitSlot.Combo) fromTheme = theme.ComboDigits;
            if (fromTheme != null) set = fromTheme;
        }

        number.SetDigits(set);
    }
}
