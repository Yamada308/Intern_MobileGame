using UnityEngine;

/// <summary>
/// 直前のゲームの結果を、シーンをまたいで渡すための入れ物(静的クラス)。
/// ゲームのシーンで ResultRecorder が書き込み、リザルトのシーンで ResultView が読む。
/// ファイルには保存しない(アプリを閉じたら消える)。
/// </summary>
public static class GameResult
{
    public static int Score;
    public static int CorrectCount;
    public static int WrongCount;
    public static int BestCombo;
    public static int PeakViewers;
    public static int CoinsEarned;

    /// 正解率(0〜100)。1回も判定していなければ 0
    public static int AccuracyPercent
    {
        get
        {
            int total = CorrectCount + WrongCount;
            if (total <= 0) return 0;
            return Mathf.RoundToInt(100f * CorrectCount / total);
        }
    }

    public static void Clear()
    {
        Score = 0;
        CorrectCount = 0;
        WrongCount = 0;
        BestCombo = 0;
        PeakViewers = 0;
        CoinsEarned = 0;
    }

    // エディタで「ドメインリロードなし」で再生しても、前回の結果を引きずらないようにする
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState()
    {
        Clear();
    }
}
