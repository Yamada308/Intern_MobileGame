/// <summary>
/// チャットの行の種類(見た目を分ける単位)。
/// テーマ(ChatTheme)は、この3種類ごとに見た目を持つ。
/// </summary>
public enum ChatRowKind
{
    Normal,   // 通常コメント(挨拶・雰囲気のコメントも含む)
    Super,    // スパチャ
    Troll,    // 悪いコメント(アンチ)
}
