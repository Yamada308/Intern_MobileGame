using UnityEngine;

/// <summary>
/// 判定の結果を聞いて、失敗(不正解)のときに演出をまとめて鳴らす担当。
/// 画面の揺れ(ScreenShake)・赤いフラッシュ(FlashOverlay)・振動(HapticFeedback)を呼ぶだけ。
/// それぞれのやり方は知らない。使わない演出は、欄を空にしておけば飛ばされる。
/// 成功のときは、軽い振動だけ出せる(0 のままなら出さない)。
/// </summary>
public class FailEffectPlayer : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] SwipeJudge judge;
    [SerializeField] ScreenShake shake;       // 任意
    [SerializeField] FlashOverlay flash;      // 任意

    [Header("振動(ミリ秒。0 なら振動しない)")]
    [SerializeField] int failVibrateMs = 80;      // 失敗のとき
    [SerializeField] int successVibrateMs = 0;    // 成功のとき(軽い振動が欲しければ 10〜15)

    void OnEnable()
    {
        judge.Judged += OnJudged;
    }

    void OnDisable()
    {
        judge.Judged -= OnJudged;
    }

    void OnJudged(bool correct)
    {
        if (correct)
        {
            HapticFeedback.Vibrate(successVibrateMs);
            return;
        }

        if (shake != null) shake.Play();
        if (flash != null) flash.Play();
        HapticFeedback.Vibrate(failVibrateMs);
    }
}
