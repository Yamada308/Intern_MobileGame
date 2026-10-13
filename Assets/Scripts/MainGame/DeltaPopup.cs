using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// 「+100」「-30」のような増減の数字を、数字の下などに出して、少ししたら消す担当。
/// どの画面でも使える。何の増減かは知らない(渡された数字を見せるだけ)。
/// ・Show(増減) : 表示中にまた呼ぶと、足し合わせて見せる(連続で +100 +100 → +200)
/// ・Stay Visible をONにすると、消えずに出しっぱなし(リザルト用)
/// </summary>
public class DeltaPopup : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    [SerializeField] string positiveFormat = "+{0}";   // 増えたとき。{0} が数字
    [SerializeField] string negativeFormat = "{0}";    // 減ったとき。数字に「-」が付く
    [SerializeField] Color positiveColor = new Color(0.35f, 0.9f, 0.45f, 1f);
    [SerializeField] Color negativeColor = new Color(1f, 0.4f, 0.4f, 1f);

    [Header("表示の時間")]
    [SerializeField] float startDelay = 0f;     // 出るまでの待ち(秒)
    [SerializeField] float holdSeconds = 0.8f;  // 最後に増減してから、消え始めるまで(秒)
    [SerializeField] float fadeSeconds = 0.4f;  // 消えるまでの時間(秒)
    [SerializeField] bool stayVisible = false;  // ONなら消えない
    [SerializeField] bool accumulate = false;   // ONなら、表示中の増減を足し合わせる(+100 +100 → +200)。OFFなら最新の増減だけ

    int sum;                 // 表示中の増減の合計
    Coroutine running;

    void Awake()
    {
        Hide();
    }

    /// 増減の数字を出す
    public void Show(int delta)
    {
        if (text == null || delta == 0)
        {
            return;
        }

        bool showing = running != null;   // 表示中か
        if (showing)
        {
            StopCoroutine(running);
        }
        else
        {
            sum = 0;   // 新しく出し始めるときは、合計をリセット
        }

        // 足し合わせないときは、毎回やり直す。足し合わせるときも、増減の向きが変わったら出し直す
        if (!accumulate)
        {
            sum = 0;
        }
        else if ((sum > 0 && delta < 0) || (sum < 0 && delta > 0))
        {
            sum = 0;
        }

        sum += delta;
        running = StartCoroutine(Play());
    }

    /// すぐ消す
    public void Hide()
    {
        if (running != null)
        {
            StopCoroutine(running);
            running = null;
        }
        sum = 0;
        if (text != null)
        {
            text.text = "";
        }
    }

    IEnumerator Play()
    {
        if (startDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(startDelay);
        }

        Draw();
        text.alpha = 1f;

        if (stayVisible)
        {
            running = null;
            yield break;
        }

        yield return new WaitForSecondsRealtime(holdSeconds);

        float elapsed = 0f;
        while (elapsed < fadeSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            text.alpha = 1f - Mathf.Clamp01(elapsed / fadeSeconds);
            yield return null;
        }

        running = null;
        Hide();
    }

    void Draw()
    {
        string format = positiveFormat;
        Color color = positiveColor;
        if (sum < 0)
        {
            format = negativeFormat;
            color = negativeColor;
        }

        text.text = format.Replace("{0}", sum.ToString("N0", CultureInfo.InvariantCulture));
        text.color = color;
    }
}
