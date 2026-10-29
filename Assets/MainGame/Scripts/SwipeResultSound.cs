using UnityEngine;

/// <summary>
/// 成功・失敗の判定が出たときに、効果音を鳴らす担当(ゲームのシーンに置く)。
/// 判定は SwipeJudge の Judged(true = 成功)を聞くだけ。判定や点数は知らない。
/// 通常コメントのスワイプ・スーパーチャットの獲得・放置やタップ失敗(ミス)の、どれでも鳴る。
/// 音は Wwise のイベントを Inspector に入れる(空なら、その音は鳴らさない)。
/// </summary>
public class SwipeResultSound : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] SwipeJudge judge;   // 空なら、シーンから自動で探す

    [Header("効果音(Wwise のイベント)")]
    [SerializeField] AK.Wwise.Event successSE;
    [SerializeField] AK.Wwise.Event failSE;

    void Awake()
    {
        if (judge == null) judge = FindFirstObjectByType<SwipeJudge>();
    }

    void OnEnable()
    {
        if (judge != null) judge.Judged += OnJudged;
    }

    void OnDisable()
    {
        if (judge != null) judge.Judged -= OnJudged;
    }

    void OnJudged(bool correct)
    {
        if (AudioManager.Instance == null) return;

        if (correct) AudioManager.Instance.PlaySE(successSE);
        else AudioManager.Instance.PlaySE(failSE);
    }
}
