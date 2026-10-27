using UnityEngine;

/// <summary>
/// 配信画面の見た目のセット(テーマ)。
/// ・チャットの行の見た目(通常・スパチャ・アンチの3種類)
/// ・画面のパーツの見た目(視聴者数のベルト、コメント領域の背景など)
/// Project ビューで右クリック → Create → StreamGame → Chat Theme で作る。
/// どれを使うかは決めない(ChatThemeProvider の仕事)。
/// </summary>
[CreateAssetMenu(menuName = "StreamGame/Chat Theme", fileName = "ChatTheme")]
public class ChatTheme : ScriptableObject
{
    [Header("テーマの情報")]
    [SerializeField] string themeId = "default";   // ショップの商品とひもづけるためのID(重複させない)
    [SerializeField] string displayName = "標準";

    [Header("行の種類ごとの見た目")]
    [SerializeField] RowStyle normal = new RowStyle();
    [SerializeField] RowStyle superChat = new RowStyle();
    [SerializeField] RowStyle troll = new RowStyle();

    [Header("画面のパーツの見た目(使うものだけ登録する)")]
    [SerializeField] SlotStyle[] slots;

    [Header("数字と倍率の画像(使うものだけ登録する。空なら、シーンに置いたときのまま)")]
    [SerializeField] DigitSet scoreDigits;                    // スコア(収益)の数字 0〜9
    [SerializeField] DigitSet comboDigits;                    // コンボ数の数字 0〜9
    [SerializeField] MultiplierSpriteEntry[] multiplierSprites;   // 倍率ごとの画像(1, 1.5, 2, 3, 4)

    [Header("拍ごとの演出(UI の縮みと波紋)")]
    [SerializeField] BeatStyle beat = new BeatStyle();

    [Header("スワイプの演出(梅花と風)")]
    [SerializeField] SwipeEffectStyle swipeEffect = new SwipeEffectStyle();

    public SwipeEffectStyle SwipeEffect
    {
        get { return swipeEffect; }
    }

    public BeatStyle Beat
    {
        get { return beat; }
    }

    public DigitSet ScoreDigits
    {
        get { return scoreDigits; }
    }

    public DigitSet ComboDigits
    {
        get { return comboDigits; }
    }

    public MultiplierSpriteEntry[] MultiplierSprites
    {
        get { return multiplierSprites; }
    }

    public string ThemeId
    {
        get { return themeId; }
    }

    public string DisplayName
    {
        get { return displayName; }
    }

    /// 行の種類に合う見た目を返す
    public RowStyle GetStyle(ChatRowKind kind)
    {
        switch (kind)
        {
            case ChatRowKind.Super:
                return superChat;
            case ChatRowKind.Troll:
                return troll;
            default:
                return normal;
        }
    }

    /// スロットに合う見た目を探す。登録がなければ false
    public bool TryGetSlot(ThemeSlot slot, out SlotStyle style)
    {
        style = null;
        if (slots == null) return false;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null && slots[i].slot == slot)
            {
                style = slots[i];
                return true;
            }
        }
        return false;
    }
}
