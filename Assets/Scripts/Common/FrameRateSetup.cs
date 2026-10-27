using UnityEngine;

// 起動時に1回だけ、目標フレームレートを設定する(シーンへの配置は不要)
public static class FrameRateSetup
{
    private const int TargetFps = 60;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Apply()
    {
        Application.targetFrameRate = TargetFps;
    }
}
