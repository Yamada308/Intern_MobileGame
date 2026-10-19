using System.Collections;
using UnityEngine;

/// <summary>
/// ランクごとの演出を出す担当(リザルトのシーンに置く)。
/// ランクが出た瞬間に、画面を一度だけ「ドン」と揺らして(S は強く、B は弱く)、ランクの文字の周りに、光る輪を出し続ける。
/// ランクの計算や表示は知らない(RankView が Play(ランク) を呼ぶ)。傘の遷移が終わってから始める。
/// ・Shake  : 画面を揺らす部品(ScreenShake)。揺らしたい UI を、その Targets に入れておく
/// ・Ring   : 光る輪の Image に付けた GlowRing(ランクの文字の背後に置く)
/// そのほか、きらめき(Sparkles)・ランク画像のゆれ(Rank Motion)・背景のゆれ(Background Motion)・放射光(Rays)も、
/// つなげば出せる(つながなければ何もしない)。
/// ランクごとの数字は Entries で変える(初期値は S 強く金色 / A ふつうにピンク / B 弱く白)。
/// </summary>
public class RankEffect : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] ScreenShake shake;
    [SerializeField] GlowRing ring;

    [Header("つなぐもの(任意)")]
    [SerializeField] SparkleField sparkles;
    [SerializeField] IdleMotion rankMotion;
    [SerializeField] IdleMotion backgroundMotion;
    [SerializeField] GameObject rays;

    [Header("設定")]
    [SerializeField] float startDelay = 0.2f;       // 画面が見えてから始めるまでの待ち(秒)
    [SerializeField] RankEffectEntry[] entries = RankEffectEntry.Defaults();

    /// ランクの演出を始める(傘の遷移が終わるまで待つ)
    public void Play(string rank)
    {
        StopAllCoroutines();
        StartCoroutine(Run(rank));
    }

    IEnumerator Run(string rank)
    {
        while (SceneTransition.IsBusy) yield return null;
        if (startDelay > 0f) yield return new WaitForSecondsRealtime(startDelay);

        RankEffectEntry e = Find(rank);
        if (e == null)
        {
            Stop();
            yield break;
        }

        // ドンと揺らす(一度だけ)
        if (shake != null && e.shakePower > 0f)
        {
            shake.Play(e.shakePower);
        }

        // 光る輪(ずっと)
        if (ring != null)
        {
            if (e.ring) ring.Begin(e.ringColor, e.ringScale, e.ringPulse, e.ringSeconds);
            else ring.Stop();
        }

        // ここから下は、つないだときだけ
        if (sparkles != null)
        {
            sparkles.Begin(e.sparkle);
            if (e.burst > 0) sparkles.Burst(e.burst);
        }

        if (rankMotion != null)
        {
            rankMotion.Begin(e.bobAmplitude, e.bobSeconds, e.pulseAmount, e.pulseSeconds, 0f);
        }

        if (backgroundMotion != null)
        {
            backgroundMotion.Begin(0f, 1f, e.bgPulseAmount, e.bgPulseSeconds, 0f);
        }

        if (rays != null)
        {
            rays.SetActive(e.rays);
            if (e.rays)
            {
                IdleMotion spin = rays.GetComponent<IdleMotion>();
                if (spin == null) spin = rays.AddComponent<IdleMotion>();
                spin.Begin(0f, 1f, 0.05f, 3f, e.raysSpin);
            }
        }
    }

    /// 演出を止める
    public void Stop()
    {
        StopAllCoroutines();
        if (ring != null) ring.Stop();
        if (sparkles != null) sparkles.Stop();
        if (rankMotion != null) rankMotion.Stop();
        if (backgroundMotion != null) backgroundMotion.Stop();
        if (rays != null) rays.SetActive(false);
    }

    RankEffectEntry Find(string rank)
    {
        if (entries == null) return null;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] != null && entries[i].rank == rank) return entries[i];
        }
        return null;
    }
}
