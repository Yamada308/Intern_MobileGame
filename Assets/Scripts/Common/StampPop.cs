using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 画像を「スタンプを押したように」出す担当。どの画面でも使える。付けたオブジェクトが、押されるスタンプになる。
/// 大きく・薄い状態から、勢いよく落ちてきて「ポン」と着地し、少しつぶれて、ぽよんと戻る。少しだけ斜めに傾いて止まる。
/// ・Hide()                      : 見えない状態にしておく(押す前)
/// ・Play(着地したときの処理)   : 押す。着地の瞬間に、渡した処理を呼ぶ(揺れや振動はそちらで)。StartCoroutine で動かす
/// 何を出すか・いつ出すかは知らない。ゲームの時間が止まっていても動く。
/// </summary>
public class StampPop : MonoBehaviour
{
    [Header("落ちてくる")]
    [SerializeField] float startScale = 2.6f;      // 押す前の大きさ(大きいほど、高いところから落ちてくる)
    [SerializeField] float dropSeconds = 0.14f;    // 落ちる時間(短いほど、勢いがある)
    [SerializeField] float startTilt = 18f;        // 落ちるときの、余分な傾き(度)

    [Header("着地")]
    [SerializeField] float finalTilt = -8f;        // 押し終わったときの傾き(度。マイナスで右に傾く、0 でまっすぐ)
    [SerializeField] Vector2 squash = new Vector2(1.12f, 0.86f);   // 着地の瞬間のつぶれ方(横, 縦)
    [SerializeField] float settleSeconds = 0.3f;   // つぶれてから、元の大きさに戻るまで(秒)

    CanvasGroup group;
    RectTransform rect;

    void Awake()
    {
        Init();
    }

    void Init()
    {
        if (rect != null) return;
        rect = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        group.interactable = false;
        group.blocksRaycasts = false;
    }

    /// 見えない状態にしておく
    public void Hide()
    {
        Init();
        group.alpha = 0f;
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;
    }

    /// 押す(StartCoroutine で動かす)。着地の瞬間に onLanded を呼ぶ(なければ null)
    public IEnumerator Play(Action onLanded)
    {
        Init();

        // 落ちる(だんだん速く。落ちながら、はっきり見えてくる)
        float elapsed = 0f;
        while (elapsed < dropSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsed / dropSeconds);
            float fall = p * p;                               // 最初はゆっくり、最後は速く
            float scale = Mathf.Lerp(startScale, 1f, fall);
            float tilt = finalTilt + startTilt * (1f - fall);

            rect.localScale = new Vector3(scale, scale, 1f);
            rect.localRotation = Quaternion.Euler(0f, 0f, tilt);
            group.alpha = Mathf.Clamp01(p * 2.5f);
            yield return null;
        }

        // 着地(ここで、揺れや振動などを呼んでもらう)
        group.alpha = 1f;
        rect.localRotation = Quaternion.Euler(0f, 0f, finalTilt);
        if (onLanded != null) onLanded();

        // つぶれてから、ぽよんと戻る
        elapsed = 0f;
        while (elapsed < settleSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsed / settleSeconds);
            float wobble = Mathf.Exp(-5f * p) * Mathf.Cos(p * Mathf.PI * 3f);   // 1 → 0 へ、揺れながら小さくなる
            float x = 1f + (squash.x - 1f) * wobble;
            float y = 1f + (squash.y - 1f) * wobble;
            rect.localScale = new Vector3(x, y, 1f);
            yield return null;
        }

        rect.localScale = Vector3.one;
    }
}
