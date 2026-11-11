using UnityEngine;

/// <summary>
/// ボタンを押したらBGMを再生・
/// </summary>

public class PlayBGMButton : MonoBehaviour
{
    public AK.Wwise.Event BGM;

    //切り替え時のフェード時間 1000 = 1s
    [Header("フェード時間")]
    [SerializeField] private int fadeMs = 1000;

    public void Play()
    {
        AudioManager.Instance.PlayBGM(BGM, fadeMs);
    }

    public void Stop()
    {
        AudioManager.Instance.StopBGM(fadeMs);
    }
}
