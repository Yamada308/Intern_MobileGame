using UnityEngine;

/// <summary>
/// スマホを震わせるだけの担当(Android)。
/// どの画面からでも HapticFeedback.Vibrate(ミリ秒) で呼べる。エディタやAndroid以外では何もしない。
/// Enabled を false にすると、振動を全部止められる(将来の設定画面用)。
/// </summary>
public static class HapticFeedback
{
    /// 振動を使うか(設定画面などで切り替えられる)
    public static bool Enabled = true;

#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaObject vibrator;
    static int sdkVersion;
    static bool initialized;

    static void Init()
    {
        initialized = true;
        try
        {
            using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            }
            using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                sdkVersion = version.GetStatic<int>("SDK_INT");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("HapticFeedback: 振動の準備に失敗しました: " + e.Message);
            vibrator = null;
        }
    }
#endif

    /// 指定したミリ秒だけ震わせる(目安: 軽い=10〜20, 普通=40〜60, 強い=80〜150)
    public static void Vibrate(long milliseconds)
    {
        if (!Enabled || milliseconds <= 0)
        {
            return;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!initialized)
        {
            Init();
        }

        if (vibrator == null)
        {
            Handheld.Vibrate();   // 準備できなかったときの予備(これを書いておくと、ビルド時に振動の許可が自動で入る)
            return;
        }

        try
        {
            if (sdkVersion >= 26)
            {
                // Android 8.0 以降
                using (AndroidJavaClass effect = new AndroidJavaClass("android.os.VibrationEffect"))
                using (AndroidJavaObject oneShot = effect.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, -1))
                {
                    vibrator.Call("vibrate", oneShot);
                }
            }
            else
            {
                vibrator.Call("vibrate", milliseconds);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("HapticFeedback: 振動に失敗しました: " + e.Message);
        }
#endif
    }
}
