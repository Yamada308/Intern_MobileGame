using System;
using UnityEngine;

/// <summary>
/// タグごとに、チャットの行の見た目(RowStyle)を決める担当。
/// 例: troll のコメントだけ、背景の形とフレームを変える。
/// 何を流すか(CommentSpawner)や、見た目の反映のしかた(ChatRow)は知らない。
/// 登録のないタグは、Prefab の見た目のまま。
/// </summary>
public class ChatRowStyler : MonoBehaviour
{
    [Serializable]
    public class TagStyle
    {
        public string tag = "troll";
        public RowStyle style = new RowStyle();
    }

    [Header("タグごとの見た目")]
    [SerializeField] TagStyle[] styles;

    [Header("設定")]
    [SerializeField] bool enableStyles = true;   // OFF にすると、全部ふつうの見た目(見た目で判別できなくする)

    /// 行に、タグに合う見た目を反映する(登録がなければ何もしない)
    public void Apply(ChatRow row, string tag)
    {
        if (!enableStyles) return;
        if (styles == null) return;

        foreach (var s in styles)
        {
            if (s.tag != tag) continue;
            row.ApplyStyle(s.style);
            return;
        }
    }
}
