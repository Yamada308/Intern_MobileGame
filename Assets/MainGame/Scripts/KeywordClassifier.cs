using System;
using UnityEngine;

/// <summary>
/// キーワードでコメントのタグを判定する。ルールは keywords.json(TextAsset)から読む。
/// ルールは上から順に調べ、最初に当たったものを採用する。
/// AI判定ができたら、同じ CommentClassifier を継承した別スクリプトに差し替える。
/// </summary>
public class KeywordClassifier : CommentClassifier
{
    [SerializeField] TextAsset keywordJson;   // keywords.json をドラッグ

    KeywordData data;   // JSONの内容を格納する

    void Awake()
    {
        Load();
    }

    void Load()
    {
        if (keywordJson == null)
        {
            // 未登録の場合は警告を出すだけで続行する(判定は常に「該当なし」になる)
            Debug.LogWarning("KeywordClassifier: Keyword Json が未登録です。判定は行われません。", this);
            return;
        }

        try
        {
            data = JsonUtility.FromJson<KeywordData>(keywordJson.text);
        }
        catch (ArgumentException e) // JsonUtility.FromJson() は書式エラーで例外を投げる
        {
            Debug.LogError("keywords.json の書式エラー: " + e.Message, this);
            data = null;
            return;
        }

        if (data == null) return;
        if (data.rules == null) data.rules = new KeywordRule[0];
    }

    public override void Classify(string text, Action<string> onResult)
    {
        if (data == null)
        {
            onResult(null);
            return;
        }

        foreach (var rule in data.rules)
        {
            if (rule.words == null) continue;
            foreach (var word in rule.words)
            {
                if (string.IsNullOrEmpty(word)) continue;
                if (text.Contains(word))
                {
                    onResult(rule.tag);
                    return;
                }
            }
        }
        onResult(null); // どれにも当たらなかった
    }
}