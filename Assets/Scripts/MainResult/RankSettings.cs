using System;

// rank.json の中身(評価基準 + ランク別コメント + ランク別の色)
[Serializable]
public class RankSettings
{
    public float accuracyWeight = 70f; // 正解率の配点
    public float comboWeight = 30f;    // コンボ率の配点
    public int sRank = 90;             // この点以上でS
    public int aRank = 70;             // この点以上でA
    public int bRank = 50;             // この点以上でB(未満はC)
    public RankCommentEntry[] comments = new RankCommentEntry[0];
    public RankThemeEntry[] themes = new RankThemeEntry[0];
}
