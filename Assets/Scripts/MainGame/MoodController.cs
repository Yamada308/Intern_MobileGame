using UnityEngine;

/// <summary>
/// チャットの雰囲気(コメントのタグ)を決める担当。
/// 優先順位: ①一時的な上書き(プレイヤーのコメントへの反応など) > ②時間割 > ③基本タグ
/// 誰がタグを使うか(CommentSpawner)や、どう判定するか(CommentClassifier)は知らない。
/// </summary>
public class MoodController : MonoBehaviour
{
    [System.Serializable]
    public struct Phase
    {
        public float startSec;  // 配信開始から何秒後にこのタグになるか
        public string tag;
    }

    [Header("基本")]
    [SerializeField] string baseTag = "idle";   // 時間割が無いとき・始まる前のタグ

    [Header("時間割(開始秒が小さい順でなくてもOK)")]
    [SerializeField] bool useSchedule = true;
    [SerializeField]
    Phase[] schedule =
    {
        new Phase { startSec = 0f,  tag = "idle" },
        new Phase { startSec = 20f, tag = "hype" },
        new Phase { startSec = 60f, tag = "idle" },
    };

    float startTime;        // 再生開始時刻
    string overrideTag;     // 一時的に上書きするタグ
    float overrideUntil;    // 上書きの終了時刻

    /// 今のタグ(コメントを流すときはこれを読む)
    public string Tag
    {
        get
        {
            if (overrideTag != null && Time.time < overrideUntil) return overrideTag;
            return ScheduledTag();
        }
    }

    void Start()
    {
        startTime = Time.time;
    }

    /// 基本タグを切り替える(手動)。例: SetTag("hype")
    public void SetTag(string value)
    {
        baseTag = value;
    }

    /// 指定秒数だけタグを上書きする。例: Override("fail", 8f)
    public void Override(string value, float seconds)
    {
        overrideTag = value;
        overrideUntil = Time.time + seconds;
    }

    // 時間割から今のタグを決める
    string ScheduledTag()
    {
        if (!useSchedule) return baseTag;

        float elapsed = Time.time - startTime;
        string result = baseTag;
        float bestStart = -1f;

        // 経過時間以下で、いちばん開始秒が大きいものを採用する
        foreach (var p in schedule)
        {
            if (p.startSec <= elapsed && p.startSec > bestStart)
            {
                bestStart = p.startSec;
                result = p.tag;
            }
        }
        return result;
    }
}