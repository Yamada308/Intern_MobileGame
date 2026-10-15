using UnityEngine;

// ランクに合う色を探して返すだけ担当
public static class RankThemePicker
{
    public static bool TryGet(string rank, RankSettings settings, out Color background, out Color accent)
    {
        background = Color.white;
        accent = Color.white;

        if (settings.themes == null)
        {
            return false;
        }

        for (int i = 0; i < settings.themes.Length; i++)
        {
            RankThemeEntry entry = settings.themes[i];
            if (entry.rank != rank)
            {
                continue;
            }
            bool okBg = ColorUtility.TryParseHtmlString(entry.background, out background);
            bool okAccent = ColorUtility.TryParseHtmlString(entry.accent, out accent);
            return okBg && okAccent;
        }
        return false;
    }
}
