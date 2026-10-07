using UnityEngine;

/// <summary>
/// スマホのキーボードで入力欄が隠れないように、キーボードの高さ分だけ UI を持ち上げる担当。
/// 持ち上げる対象(入力バーなど)と、その分だけ下を空けるスクロール欄を指定する。
/// </summary>
public class KeyboardAvoider : MonoBehaviour
{
    [SerializeField] RectTransform canvasRect;        // canvas(画面→キャンバス単位の換算に使う)
    [SerializeField] RectTransform[] liftTargets;     // キーボードの高さ分だけ上に動かすもの(InputBar / SuperPanel)
    [SerializeField] RectTransform scrollView;        // 下の余白を増やして、入力バーに重ならないようにするもの(任意)

#if UNITY_EDITOR
    [SerializeField] float editorTestHeightPx = 0f;   // エディタ確認用:この高さ(画面ピクセル)のキーボードが出ている扱いにする
#endif

    float[] baseY;            // 持ち上げる前のY位置
    float scrollBaseBottom;   // 持ち上げる前の、スクロール欄の下の余白
    float lastLift = -1f;     // 前回の持ち上げ量(変わったときだけ更新するため)

    void Start()
    {
        baseY = new float[liftTargets.Length];
        for (int i = 0; i < liftTargets.Length; i++)
            baseY[i] = liftTargets[i].anchoredPosition.y;

        if (scrollView) scrollBaseBottom = scrollView.offsetMin.y;
    }

    void Update()
    {
        float lift = KeyboardHeightInCanvasUnits();
        if (Mathf.Approximately(lift, lastLift)) return; // 変わっていなければ何もしない

        lastLift = lift;
        Apply(lift);
    }

    // キーボードの高さ(キャンバス単位)。出ていなければ 0
    float KeyboardHeightInCanvasUnits()
    {
        float px = 0f;
        if (TouchScreenKeyboard.visible) px = TouchScreenKeyboard.area.height;

#if UNITY_EDITOR
        px = editorTestHeightPx; // エディタでは確認用の値を使う
#endif

        // 画面ピクセル → キャンバス単位
        return px * canvasRect.rect.height / Screen.height;
    }

    void Apply(float lift)
    {
        for (int i = 0; i < liftTargets.Length; i++)
        {
            Vector2 p = liftTargets[i].anchoredPosition;
            p.y = baseY[i] + lift;
            liftTargets[i].anchoredPosition = p;
        }

        if (scrollView)
        {
            Vector2 min = scrollView.offsetMin;
            min.y = scrollBaseBottom + lift;
            scrollView.offsetMin = min;
        }
    }
}
