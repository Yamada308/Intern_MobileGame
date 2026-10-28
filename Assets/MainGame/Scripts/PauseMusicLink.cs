using UnityEngine;

/// <summary>
/// 一時停止・再開に合わせて、今の曲(Wwise)を一時停止する・続きから鳴らす担当(ゲームのシーンに置く)。
/// どの曲かは SongStarter が知っている。拍の時計は PauseBeatClockLink の仕事。
/// 曲だけを止める(効果音は止めない)。
/// </summary>
public class PauseMusicLink : MonoBehaviour
{
    [SerializeField] PauseController pause;
    [SerializeField] SongStarter songStarter;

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
        Execute(AkActionOnEventType.AkActionOnEventType_Pause);
    }

    void OnResumed()
    {
        Execute(AkActionOnEventType.AkActionOnEventType_Resume);
    }

    // 曲のイベントに、一時停止か再開を送る(どのオブジェクトで鳴らしていても、この曲だけに効く)
    void Execute(AkActionOnEventType action)
    {
        if (songStarter == null) return;

        AK.Wwise.Event bgm = songStarter.CurrentBgm;
        if (bgm == null || !bgm.IsValid()) return;

        AkUnitySoundEngine.ExecuteActionOnEvent(bgm.Id, action, null, 0, AkCurveInterpolation.AkCurveInterpolation_Linear);
    }
}
