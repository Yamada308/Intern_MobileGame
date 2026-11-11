using UnityEngine;
using System.Collections;

public class EffectScaleCurve : MonoBehaviour
{
    [Header("拡大アニメーション設定")]
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("上下バウンド設定")]
    [Tooltip("上下に揺れる高さ")]
    [SerializeField] private float bounceHeight = 0.2f;
    [Tooltip("上下に揺れる速さ")]
    [SerializeField] private float bounceSpeed = 5f;

    private Vector3 originalScale;
    private Vector3 originalPosition;

    // 拡大が終わったかどうかを保持するフラグ
    public bool IsScaledUp { get; private set; } = false;

    void Start()
    {
        originalScale = transform.localScale;
        originalPosition = transform.localPosition;
        transform.localScale = Vector3.zero;
        IsScaledUp = false; // 初期化時は未完了
        StartCoroutine(ScaleUpRoutine());
    }

    IEnumerator ScaleUpRoutine()
    {
        // フェードインが完了するまで待機する ---
        if (Fade.Instance != null)
        {
            yield return new WaitUntil(() => Fade.Instance.IsFadeInComplete);
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            //カーブの値
            float curveValue = scaleCurve.Evaluate(t);
            transform.localScale = originalScale * curveValue;

            yield return null;
        }

        transform.localScale = originalScale;

        // 拡大アニメーションが完了
        IsScaledUp = true;

        //拡大後のバウンド
        while (true)
        {
            float yOffset = Mathf.Sin(Time.time * bounceSpeed) * bounceHeight;
            transform.localPosition = originalPosition + new Vector3(0f, yOffset, 0f);

            yield return null;
        }
    }
}