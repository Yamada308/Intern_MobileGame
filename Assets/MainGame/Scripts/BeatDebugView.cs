using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 拍が合っているか、目と耳で確かめるための表示(確認用。確認が済んだら外してよい)。
/// 拍ごとに画像が光り、拍の番号を文字で出す。曲のドン(拍)と光るタイミングが合うかを見る。
/// 「4拍目ごと」は色を変えて、小節の頭が分かるようにする。BeatClock の拍を見るだけ。
/// </summary>
public class BeatDebugView : MonoBehaviour
{
    [SerializeField] BeatClock clock;
    [SerializeField] Graphic flash;           // 拍ごとに光らせる画像(小さな四角でよい)
    [SerializeField] TMP_Text label;          // 任意。拍の番号を出す
    [SerializeField] Color beatColor = Color.white;
    [SerializeField] Color barColor = new Color(1f, 0.8f, 0.2f, 1f);   // 小節の頭(4拍ごと)
    [SerializeField] float fadeSeconds = 0.15f;

    float brightness;

    void OnEnable()
    {
        if (clock != null) clock.BeatPassed += OnBeat;
    }

    void OnDisable()
    {
        if (clock != null) clock.BeatPassed -= OnBeat;
    }

    void OnBeat(int beat)
    {
        brightness = 1f;
        if (flash != null)
        {
            Color c = beatColor;
            if (beat % 4 == 0) c = barColor;
            c.a = 1f;
            flash.color = c;
        }
        if (label != null) label.text = "beat " + beat + "  (" + (beat / 4) + ":" + (beat % 4 + 1) + ")";
    }

    void Update()
    {
        if (flash == null) return;

        if (brightness > 0f && fadeSeconds > 0f)
        {
            brightness = Mathf.Max(0f, brightness - Time.unscaledDeltaTime / fadeSeconds);
        }
        Color c = flash.color;
        c.a = brightness;
        flash.color = c;
    }
}
