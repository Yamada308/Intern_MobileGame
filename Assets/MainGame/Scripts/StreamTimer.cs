using TMPro;
using UnityEngine;

/// <summary>
/// 配信経過時間の担当。再生開始から数え、画面に表示する。
/// 開始時間(下駄)を設定すると、途中から始まった配信のように見せられる。
/// 表示以外のこと(コメントや視聴者数)は知らない。
/// </summary>
public class StreamTimer : MonoBehaviour
{
    [SerializeField] TMP_Text timerText;                 // 経過時間の表示枠
    [SerializeField] string prefix = "配信 ";            // 表示の前に付ける文字

    [Header("開始時間(下駄)")]
    [SerializeField] int startHours = 0;
    [SerializeField, Range(0, 59)] int startMinutes = 0;
    [SerializeField, Range(0, 59)] int startSeconds = 0;

    float elapsed;      // 経過秒(下駄を含む)
    int shownSecond = -1; // 最後に表示した秒(同じ秒の間は書き換えない)

    /// 経過秒(下駄を含む)
    public float Elapsed
    {
        get { return elapsed; }
    }

    void Start()
    {
        elapsed = startHours * 3600f + startMinutes * 60f + startSeconds;
        Refresh();
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        Refresh();
    }

    void Refresh()
    {
        if (!timerText) return;

        int total = (int)elapsed;
        if (total == shownSecond) return; // 秒が変わっていなければ何もしない
        shownSecond = total;

        int h = total / 3600;
        int m = (total % 3600) / 60;
        int s = total % 60;

        // 1時間未満は「分:秒」、1時間以上は「時:分:秒」
        if (h > 0)
            timerText.text = prefix + h + ":" + m.ToString("00") + ":" + s.ToString("00");
        else
            timerText.text = prefix + m + ":" + s.ToString("00");
    }
}
