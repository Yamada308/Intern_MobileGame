using UnityEngine;

/// <summary>
/// 一時停止・再開に合わせて、拍の時計(BeatClock)を止める・続ける担当(ゲームのシーンに置く)。
/// 拍の時計は、ゲームの時間(Time.timeScale)とは別の時間で進むので、これがないとポーズ中も拍が進んでしまう。
/// </summary>
public class PauseBeatClockLink : MonoBehaviour
{
    [SerializeField] PauseController pause;
    [SerializeField] BeatClock clock;

    void OnEnable()
    {
        if (pause == null) return;
        pause.Paused += OnPaused;
        pause.Resumed += OnResumed;
    }

    void OnDisable()
    {
        if (pause == null) return;
        pause.Paused -= OnPaused;
        pause.Resumed -= OnResumed;
    }

    void OnPaused()
    {
        if (clock != null) clock.Pause();
    }

    void OnResumed()
    {
        if (clock != null) clock.Resume();
    }
}
