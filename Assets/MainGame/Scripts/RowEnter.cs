using System.Collections;
using UnityEngine;

/// <summary>
/// 新しいコメントの行が出るときの、短い登場アニメーション(ChatRow に自動で付く)。
/// 小さい状態から、少し弾んで元の大きさになり、同時に透明から出てくる。上の行から順に、少しずつ遅れて出る。
/// 行の位置は、レイアウトが決めたまま動かさない(大きさと透明度だけを変える)。
/// 登場中にスワイプされたら、アニメーションをやめて、スワイプの動きに任せる。
/// </summary>
public class RowEnter : MonoBehaviour
{
    [SerializeField] float seconds = 0.22f;          // 出るまでの時間
    [SerializeField] float staggerSeconds = 0.06f;   // 1行ごとに遅らせる時間(上の行から順に)
    [SerializeField, Range(0.5f, 1f)] float startScale = 0.85f;
    [SerializeField] float overshoot = 1.7f;         // 弾み具合(0 = 弾まない)

    SwipeableRow swipe;
    Coroutine co;

    /// order は、上から何番目か(0 から)。出る前に呼ぶ
    public void Play(int order)
    {
        CanvasGroup group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();

        // 出る前から隠しておく(一瞬、全部出てしまわないように)
        group.alpha = 0f;
        transform.localScale = Vector3.one * startScale;

        swipe = GetComponent<SwipeableRow>();
        if (swipe != null) swipe.Swiped += OnSwiped;

        if (co != null) StopCoroutine(co);
        co = StartCoroutine(Run(group, order));
    }

    void OnDestroy()
    {
        if (swipe != null) swipe.Swiped -= OnSwiped;
    }

    // 登場中にスワイプされた
    void OnSwiped(SwipeableRow row, SwipeDirection direction)
    {
        if (co != null)
        {
            StopCoroutine(co);
            co = null;
        }
        transform.localScale = Vector3.one;
    }

    IEnumerator Run(CanvasGroup group, int order)
    {
        float wait = order * staggerSeconds;
        float t = 0f;
        while (t < wait)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        t = 0f;
        float length = Mathf.Max(0.01f, seconds);
        while (t < length)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / length);
            float eased = EaseOutBack(k);
            float scale = Mathf.LerpUnclamped(startScale, 1f, eased);
            transform.localScale = Vector3.one * scale;
            group.alpha = Mathf.Clamp01(k * 2f);   // 前半で、はっきり見えるようにする
            yield return null;
        }

        transform.localScale = Vector3.one;
        group.alpha = 1f;
        co = null;
    }

    // 少し行き過ぎてから戻る動き
    float EaseOutBack(float k)
    {
        float c1 = overshoot;
        float c3 = c1 + 1f;
        float x = k - 1f;
        return 1f + c3 * x * x * x + c1 * x * x;
    }
}
