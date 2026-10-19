using System.Collections;
using UnityEngine;

/// <summary>
/// 指定した UI を、短く揺らすだけの担当。
/// 揺らしたい UI(チャット欄・上のバーなど)を Targets に入れておき、Play() を呼ぶ。
/// Play(強さ) で、揺れの強さを倍率で変えられる(1 = Inspector の Strength のまま、2 = 2倍)。
/// いつ揺らすかは知らない(それは呼ぶ側の仕事)。ゲームの時間が止まっていても動く。
/// </summary>
public class ScreenShake : MonoBehaviour
{
    [SerializeField] RectTransform[] targets;    // 揺らしたい UI(ヒエラルキーから複数ドラッグ)
    [SerializeField] float duration = 0.3f;      // 揺れる時間(秒)
    [SerializeField] float strength = 18f;       // 揺れの大きさ(ピクセル)

    Vector2[] origins;
    Coroutine running;
    float power = 1f;   // 今回の揺れの強さの倍率

    /// 揺らす(揺れている最中に呼ぶと、揺れ直す)
    public void Play()
    {
        Play(1f);
    }

    /// 強さの倍率を決めて揺らす(0.5 なら半分、2 なら2倍)
    public void Play(float strengthScale)
    {
        if (targets == null || targets.Length == 0)
        {
            return;
        }

        power = strengthScale;

        if (running == null)
        {
            // 元の位置を覚える(揺れの最中は、覚え直さない)
            origins = new Vector2[targets.Length];
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                {
                    origins[i] = targets[i].anchoredPosition;
                }
            }
        }
        else
        {
            StopCoroutine(running);
        }

        running = StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float fade = 1f - Mathf.Clamp01(elapsed / duration);     // だんだん小さく
            Vector2 offset = Random.insideUnitCircle * strength * power * fade;
            Apply(offset);
            yield return null;
        }

        Apply(Vector2.zero);
        running = null;
    }

    void Apply(Vector2 offset)
    {
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null)
            {
                targets[i].anchoredPosition = origins[i] + offset;
            }
        }
    }

    // 揺れの途中で止まっても、元の位置に戻す
    void OnDisable()
    {
        if (running != null)
        {
            StopCoroutine(running);
            running = null;
            Apply(Vector2.zero);
        }
    }
}
