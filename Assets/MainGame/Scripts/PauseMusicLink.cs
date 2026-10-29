using UnityEngine;

/// <summary>
/// 一時停止・再開に合わせて、今の曲(Wwise)を一時停止する・続きから鳴らす担当(ゲームのシーンに置く)。
/// どの曲かは SongStarter が知っている。拍の時計は PauseBeatClockLink の仕事。
/// 曲だけを止める(効果音は止めない)。
/// ※ 今は、止まらない原因を調べるために、Console にログを出している(原因が分かったら消す)。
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
        Execute(AkActionOnEventType.AkActionOnEventType_Pause, "一時停止");
    }

    void OnResumed()
    {
        Execute(AkActionOnEventType.AkActionOnEventType_Resume, "再開");
    }

    // 曲のイベントに、一時停止か再開を送る(どのオブジェクトで鳴らしていても、この曲だけに効く)
    void Execute(AkActionOnEventType action, string label)
    {
        if (songStarter == null)
        {
            Debug.LogWarning("[PauseMusicLink] " + label + ": Song Starter がつながっていません。", this);
            return;
        }

        AK.Wwise.Event bgm = songStarter.CurrentBgm;
        if (bgm == null)
        {
            Debug.LogWarning("[PauseMusicLink] " + label + ": 今の曲が null です(SongStarter がまだ曲を鳴らしていない、または曲のイベントが無効です)。", this);
            return;
        }
        if (!bgm.IsValid())
        {
            Debug.LogWarning("[PauseMusicLink] " + label + ": 曲のイベントが無効です(IsValid が false)。", this);
            return;
        }

        AKRESULT result = AkUnitySoundEngine.ExecuteActionOnEvent(bgm.Id, action, null, 0, AkCurveInterpolation.AkCurveInterpolation_Linear);
        Debug.Log("[PauseMusicLink] " + label + ": イベントID " + bgm.Id + " に送りました。結果 = " + result, this);
    }
}
