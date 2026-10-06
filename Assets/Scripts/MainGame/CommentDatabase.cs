using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// comments.json を読み込み、タグ指定でコメントを選ぶ担当。
/// 画面の表示や、いつ流すかは知らない(それぞれ ChatView / ChatController の仕事)。
/// </summary>
public class CommentDatabase : MonoBehaviour
{
    [SerializeField] TextAsset commentJson;   // comments.json をドラッグ

    CommentData data;                          // JSONの内容を格納する
    string lastText;                           // 直前に選んだコメント(同じものが連続しないようにするため)
    readonly List<string> pool = new List<string>(); // PickText()でタグに合致するコメントを一時的に入れるリスト

    /// JSONを読み込めているか
    public bool IsReady
    {
        get { return data != null; }
    }

    // 他のスクリプトの Start より先に読み込んでおく
    void Awake()
    {
        Load();
    }

    // ---------- 読み込み ----------

    void Load()
    {
        if (commentJson == null)
        {
            // まだ登録されていない場合は警告を出すだけで続行する
            Debug.LogWarning("CommentDatabase: Comment Json が未登録です。自動コメントは流れません。", this);
            return;
        }

        try
        {
            // JSONをパースして data に格納する
            data = JsonUtility.FromJson<CommentData>(commentJson.text);
        }
        catch (System.ArgumentException e) // JsonUtility.FromJson() は書式エラーで例外を投げる
        {
            Debug.LogError("comments.json の書式エラー: " + e.Message, this);
            data = null; // 念のため null にしておく
            return;
        }

        // nullチェックと配列の初期化
        if (data == null) return;
        if (data.users == null) data.users = new string[0];
        if (data.comments == null) data.comments = new CommentEntry[0];
        if (data.superChats == null) data.superChats = new SuperChatEntry[0];
    }

    // ---------- 取り出し ----------

    /// ユーザー名をランダムに1つ選ぶ。なければ名無し
    public string RandomUser()
    {
        if (data != null && data.users.Length > 0)
            return data.users[Random.Range(0, data.users.Length)];
        return "名無し";
    }

    /// 指定タグのコメントから、直前と違うものを1つ選ぶ。見つからなければ null
    public string PickText(string tag)
    {
        if (data == null) return null;

        pool.Clear();
        foreach (var c in data.comments) // コメントをループ
            if (c.tag == tag && !string.IsNullOrEmpty(c.text)) pool.Add(c.text); // タグが一致して本文が空でないものだけ

        if (pool.Count == 0) return null;          // 見つからなければnull
        if (pool.Count > 1) pool.Remove(lastText); // 直前のコメントと同じものは除外する

        lastText = pool[Random.Range(0, pool.Count)]; // ランダムに1つ選ぶ
        return lastText;
    }

    /// スパチャをランダムに1件選ぶ。なければ false
    public bool TryPickSuperChat(out SuperChatEntry result)
    {
        result = null;
        if (data == null || data.superChats.Length == 0) return false;

        result = data.superChats[Random.Range(0, data.superChats.Length)];
        return true;
    }
}
