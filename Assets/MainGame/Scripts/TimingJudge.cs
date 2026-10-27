using System;
using UnityEngine;

/// <summary>
/// ゲージが光りきる時刻からのずれを見て、天晴・上々・無念を決める担当(ゲームのシーンに置く)。
/// ずれの幅だけを持つ。点数・コンボ・表示は知らない(SwipeJudge と表示の担当の仕事)。
/// ずれ: 光りきった時刻から、早くても遅くても同じ幅で見る。
/// ※ BeatGauge の Miss After Seconds(放置で灰色になるまで)は、上々の幅と同じ値にしておく。
/// </summary>
public class TimingJudge : MonoBehaviour
{
    [SerializeField] float appareSeconds = 0.15f;   // 天晴の幅(±秒)
    [SerializeField] float joujouSeconds = 0.30f;    // 上々の幅(±秒)。これを超えたら無念

    /// ゲージの今のずれから、判定を返す。ゲージがなければ(ゲージなしのコメント)天晴
    public TimingGrade Evaluate(BeatGauge gauge)
    {
        if (gauge == null) return TimingGrade.Appare;

        double error = Math.Abs(gauge.SignedErrorSeconds);
        if (error <= appareSeconds) return TimingGrade.Appare;
        if (error <= joujouSeconds) return TimingGrade.Joujou;
        return TimingGrade.Munen;
    }
}
