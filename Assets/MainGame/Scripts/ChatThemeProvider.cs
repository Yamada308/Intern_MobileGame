using System;
using UnityEngine;

/// <summary>
/// 「今どのテーマを使うか」を持つ担当(メインゲームのシーンに1つ置く)。
/// テーマの中身や、行への当て方は知らない。
/// 将来は、ショップで選んだテーマの保存データを読んで、Select を呼ぶ。
/// </summary>
public class ChatThemeProvider : MonoBehaviour
{
    [Header("今のテーマ(空なら、Prefab の見た目のまま)")]
    [SerializeField] ChatTheme currentTheme;

    [Header("選べるテーマの一覧(IDで探すときに使う)")]
    [SerializeField] ChatTheme[] catalog;

    /// 切り替わったときに呼ばれる
    public event Action Changed;

    public ChatTheme Current
    {
        get { return currentTheme; }
    }

    /// IDでテーマを選ぶ。見つからなければ変えずに false を返す
    public bool Select(string themeId)
    {
        ChatTheme found = Find(themeId);
        if (found == null)
        {
            Debug.LogWarning("テーマ「" + themeId + "」が Catalog にありません");
            return false;
        }

        currentTheme = found;
        if (Changed != null) Changed();
        return true;
    }

    ChatTheme Find(string themeId)
    {
        if (catalog == null) return null;
        for (int i = 0; i < catalog.Length; i++)
        {
            if (catalog[i] != null && catalog[i].ThemeId == themeId) return catalog[i];
        }
        return null;
    }
}
