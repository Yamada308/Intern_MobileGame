// ---------- comments.json の形(JsonUtility 用) ----------
// データの入れ物だけ。処理は CommentDatabase が担当する。

[System.Serializable]
public class CommentEntry
{
    public string tag;    // idle / hype / fail など。自由に増やせる
    public string text;   // コメント本文
}

[System.Serializable]
public class SuperChatEntry
{
    public string text;   // スパチャの本文
    public int yen;       // 金額
}

[System.Serializable]
public class CommentData
{
    public string[] users;             // ユーザー名の候補
    public CommentEntry[] comments;    // 通常コメント(タグ付き)
    public SuperChatEntry[] superChats; // スパチャ
}
