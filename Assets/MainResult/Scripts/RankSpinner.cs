using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// ランクの画像を、X軸でくるくる回転させて、最後に本当のランクで止める担当。
/// 回し始めは速く、だんだん遅くなって、正面を向いたところで止まる。
/// 真横を向いた瞬間に次のランクに入れ替わる(裏側が逆さに見えないように、いつも表側だけ見せる)。
/// 何を表示するかは RankFace に任せる。Skip() で、回転を飛ばして今すぐ止められる。
/// ゲームの時間が止まっていても動く。
/// </summary>
public class RankSpinner : MonoBehaviour
{
    [Header("回すランク(回している間に順番に出る)")]
    [SerializeField] string[] candidates = { "C", "B", "A", "S" };

    [Header("回転")]
    [SerializeField] float startDelay = 0.3f;     // 回し始めるまでの待ち(秒)
    [SerializeField] float spinSeconds = 1.8f;    // 回している時間(秒)
    [SerializeField] float turns = 3f;            // 何回転するか(多いほど速く回る)

    [Header("止まったときの動き")]
    [SerializeField] float popScale = 1.25f;      // 止まった瞬間の大きさ(1 で動かさない)
    [SerializeField] float popSeconds = 0.2f;

    Coroutine running;
    bool skip;

    /// <summary>face のランクを回して finalRank で止める。終わったら onFinished を呼ぶ。</summary>
    public void Play(RankFace face, string finalRank, Action onFinished)
    {
        if (running != null) StopCoroutine(running);
        skip = false;
        running = StartCoroutine(Run(face, finalRank, onFinished));
    }

    /// <summary>回転を飛ばして、すぐ本当のランクで止める。</summary>
    public void Skip()
    {
        skip = true;
    }

    IEnumerator Run(RankFace face, string finalRank, Action onFinished)
    {
        Transform tf = face.transform;
        Vector3 baseScale = tf.localScale;
        Quaternion baseRotation = tf.localRotation;

        // 回し始めるまでは、何も見せない
        face.Clear();
        float waited = 0f;
        while (!skip && waited < startDelay)
        {
            waited += Time.unscaledDeltaTime;
            yield return null;
        }

        if (!skip && spinSeconds > 0f && turns > 0f)
        {
            yield return Spin(face, tf, baseRotation, finalRank);
        }

        // 本当のランクで、正面を向いて止める
        face.Show(finalRank);
        tf.localRotation = baseRotation;
        yield return Pop(tf, baseScale);

        running = null;
        if (onFinished != null) onFinished();
    }

    // X軸で回転する。残りの角度 remain が 0 になったところが、正面で止まる位置
    IEnumerator Spin(RankFace face, Transform tf, Quaternion baseRotation, string finalRank)
    {
        float totalAngle = turns * 360f;
        float time = 0f;
        int lastHalf = -1;

        while (time < spinSeconds && !skip)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / spinSeconds);
            float eased = 1f - (1f - t) * (1f - t) * (1f - t);   // 最初は速く、最後はゆっくり
            float remain = totalAngle * (1f - eased);

            // 180度ごとに区切って、いつも正面側(-90〜+90度)の角度だけ使う
            int half = Mathf.FloorToInt((remain + 90f) / 180f);
            float folded = remain - half * 180f;

            if (half != lastHalf)
            {
                face.Show(RankAt(half, finalRank));
                lastHalf = half;
            }
            tf.localRotation = baseRotation * Quaternion.Euler(folded, 0f, 0f);
            yield return null;
        }
    }

    // 何枚目の面かに合わせて、見せるランクを決める(0 枚目 = 最後 = 本当のランク)
    string RankAt(int half, string finalRank)
    {
        if (half <= 0) return finalRank;
        if (candidates == null || candidates.Length == 0) return finalRank;
        return candidates[(half - 1) % candidates.Length];
    }

    // 止まった瞬間に大きくして、元の大きさに戻す
    IEnumerator Pop(Transform tf, Vector3 baseScale)
    {
        if (popScale > 1f && popSeconds > 0f)
        {
            float time = 0f;
            while (time < popSeconds)
            {
                time += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(time / popSeconds);
                float eased = 1f - (1f - t) * (1f - t) * (1f - t);
                float scale = Mathf.Lerp(popScale, 1f, eased);
                tf.localScale = baseScale * scale;
                yield return null;
            }
        }
        tf.localScale = baseScale;
    }

    void OnDisable()
    {
        running = null;
    }
}
