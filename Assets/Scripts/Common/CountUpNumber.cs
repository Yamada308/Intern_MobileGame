using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// 数字を、今の値から目標の値まで、カウントアップ(ダウン)しながら見せる担当。
/// どの画面でも使える。数字が何かは知らない(渡された数字を見せるだけ)。
/// ・CountTo(目標)   : 今見えている数字から目標までなめらかに動かす(連続で呼んでもOK)
/// ・Play(開始, 目標): 開始の数字から動かす(リザルトの演出用)
/// ・SetImmediate(値): アニメなしで即表示
/// </summary>
public class CountUpNumber : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    [SerializeField] SpriteNumber spriteNumber;  // 任意。つなぐと、文字ではなく数字の画像で見せる(その場合 Text / Format は使わない)
    [SerializeField] string format = "{0}";      // {0} が数字に入れ替わる。例: "収益 : {0}" "+{0}"
    [SerializeField] float duration = 0.4f;      // 動く時間(秒)。ゲーム中は短め、リザルトは長め
    [SerializeField] float startDelay = 0f;      // 動き始めるまでの待ち(秒)。リザルトで順番に見せたいとき用

    double shown;            // 今見えている数字
    Coroutine running;

    /// 今見えている数字から、目標までなめらかに動かす
    public void CountTo(int target)
    {
        Begin((int)System.Math.Round(shown), target);   // 見えている数字(四捨五入)から始める。切り捨てだと1だけ戻って見える
    }

    /// 開始の数字から、目標まで動かす
    public void Play(int from, int target)
    {
        Begin(from, target);
    }

    /// アニメなしで、すぐ表示する
    public void SetImmediate(int value)
    {
        Stop();
        shown = value;
        Draw(value);
    }

    void Begin(int from, int target)
    {
        Stop();
        shown = from;
        Draw(from);
        running = StartCoroutine(Animate(from, target));
    }

    void Stop()
    {
        if (running != null)
        {
            StopCoroutine(running);
            running = null;
        }
    }

    IEnumerator Animate(int from, int target)
    {
        // 傘の遷移の最中は、数え始めずに待つ(見えない間に、数え終わらないように)
        while (SceneTransition.IsBusy) yield return null;

        if (startDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(startDelay);
        }

        if (duration <= 0f || from == target)
        {
            shown = target;
            Draw(target);
            running = null;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - (1f - t) * (1f - t) * (1f - t);   // 最初は速く、終わりに向けてゆっくり
            shown = from + (target - from) * (double)eased;
            Draw((int)System.Math.Round(shown));
            yield return null;
        }

        shown = target;
        Draw(target);
        running = null;
    }

    void Draw(int value)
    {
        if (spriteNumber != null)
        {
            spriteNumber.Set(value);
            return;
        }

        if (text == null)
        {
            return;
        }
        text.text = format.Replace("{0}", value.ToString("N0", CultureInfo.InvariantCulture));
    }
}
