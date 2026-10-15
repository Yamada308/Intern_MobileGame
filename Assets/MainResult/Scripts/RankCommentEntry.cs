using System;

// ランク1つ分のコメント候補(この中からランダムで1つ選ばれる)
[Serializable]
public class RankCommentEntry
{
    public string rank;
    public string[] messages;
}
