using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>スワイプの向き。Left = NG(消す) / Right = OK(通す)</summary>
public enum SwipeDirection
{
    Left,
    Right,
}

/// <summary>
/// チャットの1行を左右にスワイプできるようにする担当(ChatRow Prefab のルートに付ける)。
/// ・横に動かした分だけ行が動き、色が変わる
/// ・一定以上動かして離すと確定(Swiped イベント)、行は飛んで消える
/// ・足りなければ元の位置に戻る
/// ・縦方向のドラッグは、親の ScrollRect にそのまま渡す(チャットのスクロールは今まで通り)
/// 良し悪しの判定は知らない(SwipeJudge の仕事)。
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class SwipeableRow : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, ILayoutSelfController
{
    [Header("つなぐもの(任意)")]
    [SerializeField] Graphic tintTarget;   // 色を変える対象(行の背景Image)

    [Header("判定")]
    [SerializeField, Range(0.1f, 0.9f)] float threshold = 0.3f; // 行の幅の何割動かしたら確定か
    [SerializeField] float tiltDegrees = 6f;                    // 動かしたときの傾き(最大)

    [Header("色")]
    [SerializeField] Color leftTint = new Color(0.9f, 0.2f, 0.2f, 0.6f);   // 左(NG)
    [SerializeField] Color rightTint = new Color(0.2f, 0.8f, 0.4f, 0.6f);  // 右(OK)

    [Header("アニメーション(秒)")]
    [SerializeField] float flyOutSeconds = 0.2f;
    [SerializeField] float snapBackSeconds = 0.15f;

    /// この行のコメントのタグ(Setup で入る)
    public string Tag { get; private set; }

    /// ON: スワイプで飛んで消えたあとも、行の場所をあけたまま残す(下の行が詰まらない)。波の担当が、入れ替えのときにまとめて消す
    public bool KeepSlot { get; set; }

    /// 今、横にずらしている量(キャンバス単位)。スワイプ前の本来の位置は、今の位置からこの量を引いた場所
    public float SlideOffset
    {
        get { return offset; }
    }

    /// スワイプが確定したときに呼ばれる
    public event Action<SwipeableRow, SwipeDirection> Swiped;

    RectTransform rect;
    CanvasGroup group;
    ScrollRect scroll;
    Canvas rootCanvas;

    bool canSwipe;       // Setup されたか(スパチャや自分のコメントは false のまま)
    bool dragging;       // 横スワイプ中
    bool forwarding;     // 縦ドラッグを ScrollRect に渡している最中
    bool finished;       // 確定済み
    float offset;        // 横にずらしている量(キャンバス単位)
    float baseX;         // レイアウトが決めた本来のX位置
    Color originalTint;
    Coroutine co;

    void Awake()
    {
        rect = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        scroll = GetComponentInParent<ScrollRect>();
        rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
    }

    /// スワイプしたときの色を変える(テーマの見た目を反映するときに、ChatRow が呼ぶ)
    public void SetTints(Color left, Color right)
    {
        leftTint = left;
        rightTint = right;
    }

    /// これ以上スワイプできないようにする(ゲージが放置されて、灰色になったときなど)
    public void Lock()
    {
        canSwipe = false;
    }

    /// スワイプできる行にする。tag は判定に使う
    public void Setup(string tag)
    {
        Tag = tag;
        canSwipe = true;
    }

    // ---------- ドラッグ ----------

    public void OnBeginDrag(PointerEventData e)
    {
        bool horizontal = Mathf.Abs(e.delta.x) > Mathf.Abs(e.delta.y);

        // スワイプできない行・確定済み・縦方向のドラッグは、ScrollRect に任せる
        if (!canSwipe || finished || !horizontal)
        {
            forwarding = true;
            if (scroll) scroll.OnBeginDrag(e);
            return;
        }

        forwarding = false;
        dragging = true;

        if (co != null)
        {
            StopCoroutine(co);
            co = null;
        }

        baseX = rect.anchoredPosition.x - offset;
        if (tintTarget) originalTint = tintTarget.color;
    }

    public void OnDrag(PointerEventData e)
    {
        if (forwarding)
        {
            if (scroll) scroll.OnDrag(e);
            return;
        }
        if (!dragging) return;

        // 画面ピクセル → キャンバス単位
        offset += e.delta.x / rootCanvas.scaleFactor;
        Apply();
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (forwarding)
        {
            forwarding = false;
            if (scroll) scroll.OnEndDrag(e);
            return;
        }
        if (!dragging) return;
        dragging = false;

        float limit = Width() * threshold;
        if (Mathf.Abs(offset) >= limit)
        {
            SwipeDirection dir = SwipeDirection.Left;
            if (offset > 0f) dir = SwipeDirection.Right;
            Finish(dir);
        }
        else
        {
            co = StartCoroutine(SnapBack());
        }
    }

    // ---------- 確定・戻る ----------

    void Finish(SwipeDirection dir)
    {
        finished = true;
        canSwipe = false;

        if (Swiped != null) Swiped(this, dir); // 判定は確定した瞬間に出す

        co = StartCoroutine(FlyOut(dir));
    }

    IEnumerator FlyOut(SwipeDirection dir)
    {
        float from = offset;
        float to = Width() * 1.3f;
        if (dir == SwipeDirection.Left) to = -to;

        float t = 0f;
        while (t < flyOutSeconds)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / flyOutSeconds);
            offset = Mathf.Lerp(from, to, k);
            group.alpha = 1f - k;
            Apply();
            yield return null;
        }
        if (KeepSlot)
        {
            // 見えなくするだけ。場所は残るので、他の行はその場から動かない
            group.alpha = 0f;
            group.blocksRaycasts = false;
            yield break;
        }
        Destroy(gameObject); // 消えると、下の行が自動で詰まる
    }

    IEnumerator SnapBack()
    {
        float from = offset;
        float t = 0f;
        while (t < snapBackSeconds)
        {
            t += Time.unscaledDeltaTime;
            offset = Mathf.Lerp(from, 0f, Mathf.Clamp01(t / snapBackSeconds));
            Apply();
            yield return null;
        }
        offset = 0f;
        Apply();
        if (tintTarget) tintTarget.color = originalTint;
        co = null;
    }

    // ---------- 見た目 ----------

    float Width()
    {
        return Mathf.Max(1f, rect.rect.width);
    }

    void Apply()
    {
        Vector2 p = rect.anchoredPosition;
        p.x = baseX + offset;
        rect.anchoredPosition = p;

        float ratio = Mathf.Clamp(offset / Width(), -1f, 1f);
        rect.localRotation = Quaternion.Euler(0f, 0f, -ratio * tiltDegrees);

        if (tintTarget && !finished)
        {
            float progress = Mathf.Clamp01(Mathf.Abs(offset) / (Width() * threshold));
            Color target = rightTint;
            if (offset < 0f) target = leftTint;
            tintTarget.color = Color.Lerp(originalTint, target, progress);
        }
    }

    // ---------- レイアウトとの調整 ----------
    // VerticalLayoutGroup は、行が増減するたびに全ての行の位置を決め直す。
    // そのとき横にずらした分が消えないよう、レイアウトが位置を決めた直後にずらし直す。

    public void SetLayoutHorizontal()
    {
        if (Mathf.Approximately(offset, 0f)) return;

        baseX = rect.anchoredPosition.x; // レイアウトが決めた本来の位置
        Vector2 p = rect.anchoredPosition;
        p.x = baseX + offset;
        rect.anchoredPosition = p;
    }

    public void SetLayoutVertical()
    {
    }
}
