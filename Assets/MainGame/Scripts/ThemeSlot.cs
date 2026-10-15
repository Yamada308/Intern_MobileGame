/// <summary>
/// テーマで見た目を差し替えられる、画面のパーツの名前(スロット)。
/// ThemedImage に、どのスロットかを選ばせる。増やしたいときは、ここに1行足す。
/// (並びを変えると、保存済みのテーマの設定がずれるので、足すときは末尾に)
/// </summary>
public enum ThemeSlot
{
    ViewerBelt,            // 視聴者数などを出すベルトの背景
    ChatAreaBackground,    // コメントが表示される領域の背景
    MultiplierPad,         // 倍率の座布団
    ComboPad,              // コンボ数の座布団
    ScorePad,              // 収益(スコア)の座布団
    MultiplierSign,        // 倍率の「×」の画像
    MultiplierSuffix,      // 倍率の「倍」の画像
}
