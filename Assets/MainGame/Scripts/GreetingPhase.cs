using UnityEngine;

/// <summary>
/// 配信の最初の数秒を「挨拶タイム」として知らせる担当。
/// 挨拶タイム中かどうか(IsActive)と、その間に流すタグ・間隔を返すだけ。
/// コメントを流すのは CommentSpawner の仕事。
/// </summary>
public class GreetingPhase : MonoBehaviour
{
    [SerializeField] float seconds = 10f;       // 挨拶タイムの長さ(秒)
    [SerializeField] string tag = "greeting";   // この間に流すタグ(comments.json のタグ名)
    [SerializeField] float interval = 0.7f;     // この間のコメント間隔(秒)

    float startTime;

    public string Tag
    {
        get { return tag; }
    }

    /// 挨拶タイム中のコメント間隔(少しばらつかせる)
    public float Interval
    {
        get { return interval * Random.Range(0.7f, 1.3f); }
    }

    /// 挨拶タイム中か
    public bool IsActive
    {
        get { return Time.time - startTime < seconds; }
    }

    void Start()
    {
        startTime = Time.time;
    }
}
