using System;
using UnityEngine;

/// <summary>
/// 着せ替え画面で選んだ「配信画面」に合わせて、ゲーム中のテーマ(背景・ベルト・コメントの枠など)を選ぶ担当(メインゲームのシーンに1つ置く)。
/// 1. 保存データ(OutFitSaveStore)から、選んでいる配信画面のアイテムIDを読む
/// 2. 表(Inspector)で、そのIDに合うテーマIDを探す
/// 3. ChatThemeProvider に、そのテーマを選ばせる
/// テーマの中身や、見た目への当て方は知らない(ChatThemeProvider と Themed〜 の仕事)。
/// キャラクターの服は、CharacterRoot の MainCharacter が読むので、ここではさわらない。
/// 配信画面を選んでいない・表にないときは、Fallback Theme Id のテーマにする。
/// 着せ替えの保存データがない(そのシーンだけで試している)ときも、Fallback になる。
/// </summary>
public class OutfitThemeSelector : MonoBehaviour
{
    [Serializable]
    public struct Entry
    {
        public int screenItemId;   // 配信画面のアイテムID(ItemList.csv の id)
        public string themeId;     // 使うテーマのID(ChatTheme の Theme Id)
    }

    [Header("つなぐもの")]
    [SerializeField] ChatThemeProvider themeProvider;   // 空なら、シーンから自動で探す

    [Header("配信画面 → テーマ")]
    [SerializeField]
    Entry[] table =
    {
        new Entry { screenItemId = 16, themeId = "Temple" },    // 雑談っぽい壁紙
        new Entry { screenItemId = 17, themeId = "Idle" },      // 歌枠っぽい壁紙
        new Entry { screenItemId = 18, themeId = "ASMR" },      // 毒うさっぽい壁紙
        new Entry { screenItemId = 19, themeId = "Game" },      // ゲームっぽい壁紙
    };

    [Header("選んでいない・表にないときのテーマ")]
    [SerializeField] string fallbackThemeId = "default";

    void Awake()
    {
        if (themeProvider == null) themeProvider = FindFirstObjectByType<ChatThemeProvider>();
    }

    void Start()
    {
        if (themeProvider == null)
        {
            Debug.LogWarning("OutfitThemeSelector: ChatThemeProvider が見つかりません。", this);
            return;
        }

        int screenId = OutFitSaveStore.LoadScreenItemId();
        string themeId = FindThemeId(screenId);

        bool selected = themeProvider.Select(themeId);
        Debug.Log("[OutfitThemeSelector] 配信画面 id=" + screenId + " → テーマ「" + themeId + "」 (" + selected + ")", this);
    }

    // 配信画面のIDに合うテーマIDを返す。なければ Fallback
    string FindThemeId(int screenId)
    {
        if (table == null) return fallbackThemeId;

        for (int i = 0; i < table.Length; i++)
        {
            if (table[i].screenItemId == screenId) return table[i].themeId;
        }
        return fallbackThemeId;
    }
}
