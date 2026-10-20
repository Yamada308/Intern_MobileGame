using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class KasumiScroll : MonoBehaviour
{
    [SerializeField][Header("スクロールスピード")] private float scrollSpeed = 200f;
    [SerializeField][Header("ループさせる横幅")] private float loopWidth = 1920f;

    private RectTransform rectTransform;
    private Vector2 startPosition;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;
    }

    void Update()
    {
        // 毎フレーム、左方向へ移動させる（右から流す場合はマイナス方向に進める）
        rectTransform.anchoredPosition += Vector2.left * scrollSpeed * Time.deltaTime;

        // 画像が左へ流れて設定した幅loopWidth分移動したら初期位置に戻す
        if (rectTransform.anchoredPosition.x <= startPosition.x - loopWidth)
        {
            // 継ぎ目がパッと途切れないように、進んだ分だけ綺麗に戻す
            float excess = (startPosition.x - rectTransform.anchoredPosition.x) - loopWidth;
            rectTransform.anchoredPosition = new Vector2(startPosition.x - excess, startPosition.y);
        }
    }
}
