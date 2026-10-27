using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 曲に合わせてタップして、拍からのずれを数字で出す確認用の部品(確認が済んだら外してよい)。
/// 付けた画像(Raycast Target を ON にした、大きな「TAP」ボタンなど)を、曲のドンに合わせて何回か押す。
/// 押した瞬間の拍からのずれ(ミリ秒)を、直近のいくつかで平均して出す。+ は拍より遅い、− は拍より早い。
/// 数字には、人の押すタイミングのくせと、画面の反応の遅れも含まれる。拍の時計(BeatClock)は、見るだけで触らない。
/// 判定の幅(天晴 ±150ms)に比べて、±50ms 以内なら、気にしなくてよい。
/// </summary>
public class BeatTapMeter : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] BeatClock clock;
    [SerializeField] TMP_Text label;
    [SerializeField] int sampleCount = 8;    // 平均に使う、直近のタップの数

    float[] samples;
    int count;
    int next;

    void Awake()
    {
        samples = new float[Mathf.Max(1, sampleCount)];
        Show("曲に合わせて、拍(ドン)でタップ");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (clock == null || !clock.IsRunning) return;

        double position = clock.BeatPosition;
        double nearest = System.Math.Round(position);
        float errorMs = (float)((position - nearest) * clock.BeatSeconds * 1000.0);

        samples[next] = errorMs;
        next = (next + 1) % samples.Length;
        if (count < samples.Length) count++;

        float sum = 0f;
        for (int i = 0; i < count; i++) sum += samples[i];
        float average = sum / count;

        string word = "遅い";
        if (average < 0f) word = "早い";

        Show("今回 " + errorMs.ToString("+0;-0") + "ms\n平均 " + average.ToString("+0;-0") + "ms(" + word + ")  n=" + count);
    }

    void Show(string message)
    {
        if (label != null) label.text = message;
    }
}
