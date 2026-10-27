using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ゲージの枠を、コメント枠(ChatRow)の右側に置く担当(Gauge のオブジェクトに付ける)。
/// 始まったときに、次のことをする。
/// ・Body の中(文字の下)から、コメント枠の直下へ移る(縦に並ぶ配置から外れる)
/// ・コメント枠の右端に、決めた幅で、上下いっぱい(余白つき)に置く
/// ・文字がゲージと重ならないよう、コメント枠の右の余白を、ゲージの幅ぶん広げる
/// 矢印の絵や光らせ方は知らない(GaugeArrowsView / GaugeSequenceView の仕事)。
/// </summary>
public class GaugeRightDock : MonoBehaviour
{
    [SerializeField] float width = 340f;            // ゲージの枠の幅(8本でも収まる広さ)
    [SerializeField] float rightMargin = 16f;       // コメント枠の右端からの余白
    [SerializeField] float verticalMargin = 14f;    // 上下の余白(この分だけ、絵が小さくなる)
    [SerializeField] float textGap = 12f;           // 文字とゲージの間の余白
    [SerializeField] Transform rowRoot;             // 空なら、親をたどって ChatRow を探す

    void Awake()
    {
        if (rowRoot == null)
        {
            ChatRow row = GetComponentInParent<ChatRow>();
            if (row != null) rowRoot = row.transform;
        }
        if (rowRoot == null) return;

        // レイアウトに並べられないようにして、コメント枠の直下へ移す
        LayoutElement element = GetComponent<LayoutElement>();
        if (element == null) element = gameObject.AddComponent<LayoutElement>();
        element.ignoreLayout = true;

        transform.SetParent(rowRoot, false);

        RectTransform r = (RectTransform)transform;
        r.anchorMin = new Vector2(1f, 0f);
        r.anchorMax = new Vector2(1f, 1f);
        r.pivot = new Vector2(1f, 0.5f);
        r.sizeDelta = new Vector2(width, -verticalMargin * 2f);
        r.anchoredPosition = new Vector2(-rightMargin, 0f);

        // 文字がゲージの下に潜らないよう、右の余白を広げる
        HorizontalLayoutGroup group = rowRoot.GetComponent<HorizontalLayoutGroup>();
        if (group != null)
        {
            RectOffset padding = group.padding;
            padding.right = Mathf.Max(padding.right, Mathf.RoundToInt(width + rightMargin + textGap));
            group.padding = padding;
        }
    }
}
