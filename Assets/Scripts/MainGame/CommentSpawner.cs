using System.Collections;
using UnityEngine;

/// <summary>
/// 自動コメントを流す担当。
/// 視聴者数(ViewerCounter)で流す量を、雰囲気(MoodController)で内容を決める。
/// ゲームの出来事から PostComment / PostSuperChat を呼んで単発で流すこともできる。
/// </summary>
public class CommentSpawner : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] CommentDatabase database;     // コメントデータ
    [SerializeField] ChatView view;                // チャット欄の表示
    [SerializeField] MoodController mood;          // 今のタグ
    [SerializeField] ViewerCounter viewers;        // 視聴者数
    [SerializeField] SuperChatManager superChats;  // スパチャ

    [Header("設定")]
    [SerializeField] bool autoComments = true;     // 自動コメントを流すか
    [SerializeField, Range(0f, 1f)] float autoSuperChatRate = 0.06f; // 自動コメントのうちスパチャにする割合
    [SerializeField] float commentsPerViewerPerSec = 0.0008f;        // 視聴者1人あたりの毎秒コメント数
    [SerializeField] Vector2 intervalClamp = new Vector2(0.15f, 4f); // コメント間隔の下限・上限(秒)

    void Start()
    {
        if (autoComments) StartCoroutine(AutoCommentLoop());
    }

    /// 指定タグのコメントを1件流す(ゲームの出来事から呼べる)。例: PostComment("fail")
    public bool PostComment(string tag)
    {
        string text = database.PickText(tag);   // 指定タグのコメントから、直前と違うものを1つ選ぶ
        if (text == null) return false;         // 見つからなければfalse
        view.AddMessage(database.RandomUser(), text);
        return true;
    }

    /// JSONのスパチャから1件流す
    public bool PostSuperChat()
    {
        SuperChatEntry s;
        if (!database.TryPickSuperChat(out s)) return false;
        superChats.Post(database.RandomUser(), s.yen, s.text);
        return true;
    }

    IEnumerator AutoCommentLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(CurrentInterval());
            if (!database.IsReady) continue;

            if (Random.value < autoSuperChatRate && PostSuperChat()) continue;
            PostComment(mood.Tag);
        }
    }

    // 視聴者数に応じたコメント間隔(視聴者が多いほど短い)
    float CurrentInterval()
    {
        float perSec = Mathf.Max(0.0001f, viewers.Viewers * commentsPerViewerPerSec);
        float interval = 1f / perSec;
        interval *= Random.Range(0.6f, 1.4f);   // ばらつき
        return Mathf.Clamp(interval, intervalClamp.x, intervalClamp.y);
    }
}
