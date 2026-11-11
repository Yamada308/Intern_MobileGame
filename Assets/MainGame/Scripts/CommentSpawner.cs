using System.Collections;
using UnityEngine;

/// <summary>
/// 自動コメントを流す担当。
/// 視聴者数(ViewerCounter)で流す量を、雰囲気(MoodController)で内容を決める。
/// 流した通常コメントは、スワイプできる行にして、判定担当(SwipeJudge)につなぐ。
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
    [SerializeField] SwipeJudge judge;             // スワイプの判定(任意)
    [SerializeField] ChatRowStyler styler;         // 行の見た目(任意。今のテーマに合わせて、通常・troll の見た目にする)
    [SerializeField] DifficultyScaler difficulty;  // 難易度(任意。あれば troll の割合とコメントの速さを難易度で決める)
    [SerializeField] GreetingPhase greeting;       // 挨拶フェーズ(任意。あれば挨拶中は自動コメントを流さない)
    [SerializeField] GoodsEffect goods;            // グッズ(任意。アンチが減るグッズで、troll の割合を下げる。空なら、シーンから自動で探す)

    [Header("設定")]
    [SerializeField] bool autoComments = true;     // 自動コメントを流すか
    [SerializeField, Range(0f, 1f)] float autoSuperChatRate = 0.06f; // 自動コメントのうちスパチャにする割合
    [SerializeField] float commentsPerViewerPerSec = 0.0008f;        // 視聴者1人あたりの毎秒コメント数
    [SerializeField] Vector2 intervalClamp = new Vector2(0.15f, 4f); // コメント間隔の下限・上限(秒)

    [Header("悪いコメント(スワイプで消す対象)")]
    [SerializeField] string trollTag = "troll";                      // JSONのタグ名
    [SerializeField, Range(0f, 1f)] float trollRate = 0.25f;         // 自動コメントのうち悪いコメントにする割合

    void Start()
    {
        if (goods == null) goods = FindFirstObjectByType<GoodsEffect>();
        if (autoComments) StartCoroutine(AutoCommentLoop());
    }

    /// 指定タグのコメントを1件流す(ゲームの出来事から呼べる)。例: PostComment("fail")
    public bool PostComment(string tag)
    {
        return PostRow(tag) != null;
    }

    /// 指定タグのコメントを1件流して、その行を返す(流せなければ null)
    public ChatRow PostRow(string tag)
    {
        string text = database.PickText(tag);   // 指定タグのコメントから、直前と違うものを1つ選ぶ
        if (text == null)
        {
            // 見つからなければnull(タグの綴り違い・JSONへの追加忘れに気づけるよう警告を出す)
            Debug.LogWarning("タグ「" + tag + "」のコメントが comments.json にありません");
            return null;
        }

        ChatRow row = view.AddMessage(database.RandomUser(), text);
        ApplyStyle(row, tag);   // 今のテーマの見た目にする
        MakeSwipeable(row, tag);
        return row;
    }

    /// 今のルール(悪いコメントの割合・雰囲気のタグ)で1件選んで流し、その行を返す(波の部品が、まとめて流すときに使う)
    public ChatRow PostNext()
    {
        if (!database.IsReady) return null;

        if (Random.value < CurrentTrollRate())
        {
            ChatRow troll = PostRow(trollTag);
            if (troll != null) return troll;
        }
        return PostRow(mood.Tag);
    }

    /// JSONのスパチャから1件流す
    public bool PostSuperChat()
    {
        SuperChatEntry s;
        if (!database.TryPickSuperChat(out s)) return false;
        superChats.Post(database.RandomUser(), s.yen, s.text);
        return true;
    }

    /// スパチャを、3回タップで獲得できる行として1件流して、その行を返す(波の部品が使う)。流せなければ null
    public ChatRow PostSuperRow()
    {
        if (!database.IsReady) return null;

        SuperChatEntry s;
        if (!database.TryPickSuperChat(out s)) return null;
        return superChats.PostTappable(database.RandomUser(), s.yen, s.text);
    }

    // タグから行の種類(通常 / troll)を決めて、見た目を当てる
    void ApplyStyle(ChatRow row, string tag)
    {
        if (styler == null) return;

        ChatRowKind kind = ChatRowKind.Normal;
        if (tag == trollTag) kind = ChatRowKind.Troll;
        styler.Apply(row, kind);
    }

    // 行をスワイプできるようにして、判定担当につなぐ
    void MakeSwipeable(ChatRow row, string tag)
    {
        SwipeableRow swipe = row.GetComponent<SwipeableRow>();
        if (swipe == null) return; // Prefab に SwipeableRow が付いていなければ、スワイプなし

        swipe.Setup(tag);
        if (judge != null) swipe.Swiped += judge.OnSwiped;
    }

    IEnumerator AutoCommentLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(CurrentInterval());
            if (!database.IsReady) continue;
            if (greeting != null && greeting.IsActive)
            {
                PostComment(greeting.Tag);   // 挨拶タイムは挨拶だけ(スパチャ・troll・通常は流さない)
                continue;
            }
            if (Random.value < autoSuperChatRate && PostSuperChat()) continue;
            if (Random.value < CurrentTrollRate() && PostComment(trollTag)) continue;

            PostComment(mood.Tag);
        }
    }

    // 悪いコメントの割合。難易度があればそちらを使う
    float CurrentTrollRate()
    {
        float rate = trollRate;
        if (difficulty != null) rate = difficulty.TrollRate;
        if (goods != null) rate *= goods.TrollRateScale;   // アンチが減るグッズ
        return rate;
    }

    // 視聴者数に応じたコメント間隔(視聴者が多いほど短い)
    float CurrentInterval()
    {
        if (greeting != null && greeting.IsActive) return greeting.Interval;
        float perSec = Mathf.Max(0.0001f, viewers.Viewers * commentsPerViewerPerSec);
        float interval = 1f / perSec;
        interval *= Random.Range(0.6f, 1.4f);   // ばらつき
        if (difficulty != null) interval /= Mathf.Max(0.1f, difficulty.SpeedMultiplier);   // 難易度が高いほど短い
        return Mathf.Clamp(interval, intervalClamp.x, intervalClamp.y);
    }
}
