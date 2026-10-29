using UnityEngine;

/// <summary>
/// 傘の遷移の効果音を鳴らす担当。いつ鳴らすか(傘が動き出す瞬間)は SceneTransition が決めて、ここを呼ぶ。
/// どの音かは、傘の設定(UmbrellaTransitionSettings の Sweep SE)が決める。
/// AudioManager がない(そのシーンだけで試している)ときや、音が未設定のときは、何もしない。
/// </summary>
public static class TransitionSound
{
    /// 傘が動き出すときの効果音を鳴らす
    public static void PlaySweep()
    {
        if (AudioManager.Instance == null) return;

        UmbrellaTransitionSettings settings = UmbrellaTransitionSettings.Load();
        if (settings == null) return;

        AudioManager.Instance.PlaySE(settings.SweepSE);
    }
}
