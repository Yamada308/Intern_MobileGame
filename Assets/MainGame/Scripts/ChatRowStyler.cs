using UnityEngine;

/// <summary>
/// 今のテーマ(ChatThemeProvider)から、行の種類に合う見た目を引いて、行に当てる担当。
/// 何を流すか(CommentSpawner)や、見た目の反映のしかた(ChatRow)は知らない。
/// テーマがなければ、Prefab の見た目のまま。
/// </summary>
public class ChatRowStyler : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] ChatThemeProvider themeProvider;

    [Header("設定")]
    [SerializeField] bool distinguishTroll = true;   // OFF にすると、悪いコメントも通常と同じ見た目にする(見た目で判別できなくする)

    /// 行に、種類に合う見た目を反映する
    public void Apply(ChatRow row, ChatRowKind kind)
    {
        if (themeProvider == null) return;

        ChatTheme theme = themeProvider.Current;
        if (theme == null) return;

        if (!distinguishTroll && kind == ChatRowKind.Troll)
        {
            kind = ChatRowKind.Normal;
        }

        row.ApplyStyle(theme.GetStyle(kind));
    }
}
