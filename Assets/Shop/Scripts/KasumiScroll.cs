using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class KasumiScroll : MonoBehaviour
{
    [SerializeField][Header("スクロールスピード")] private float scrollSpeed = 200f;

    // プログラムで自動取得
    private float loopWidth = 0;

    private RectTransform rectTransform;
    private Vector2 startPosition;

    public float LoopWidth => loopWidth;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;

        // オブジェクトのRectTransformからを自動で取得する
        loopWidth = rectTransform.rect.width;
    }

    void Update()
    {
        // 毎フレーム、左方向へ移動させる（右から流す場合はマイナス方向に進める）
        rectTransform.anchoredPosition += Vector2.left * scrollSpeed * Time.deltaTime;

        // 画像が左へ流れて設定した幅分移動したら初期位置に戻す
        if (rectTransform.anchoredPosition.x <= startPosition.x - loopWidth)
        {
            // 継ぎ目がパッと途切れないように進んだ分だけ綺麗に戻す
            float excess = (startPosition.x - rectTransform.anchoredPosition.x) - loopWidth;
            rectTransform.anchoredPosition = new Vector2(startPosition.x - excess, startPosition.y);
        }
    }
}