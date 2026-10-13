// ---------- keywords.json の形(JsonUtility 用) ----------
// データの入れ物だけ。処理は KeywordClassifier が担当する。

[System.Serializable]
public class KeywordRule
{
    public string tag;       // 当てはまったときのタグ
    public string[] words;   // どれか1つでも含まれていれば、このタグ
}

[System.Serializable]
public class KeywordData
{
    public KeywordRule[] rules;   // 上から順に調べ、最初に当たったものを採用する
}
