using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ゲージが放置されたとき、そのコメントの行を灰色にして、スワイプできなくする担当(ChatRow の Prefab のルートに付ける)。
/// ゲージの矢印の色は GaugeArrowsView が決める(ここでは触らない)。判定やコンボへの影響は知らない(判定の担当の仕事)。
/// 灰色にする: 行の中の文字・画像の色を、明るさだけ残した灰色にする。
/// </summary>
public class RowGrayOut : MonoBehaviour
{
    [SerializeField] BeatGauge gauge;     // 空なら、子から自動で探す
    [SerializeField, Range(0.2f, 1f)] float missBrightness = 0.7f;   // 灰色の明るさ(1 = 元の明るさのまま)。仕様は 70%

    [SerializeField, Range(0.7f, 1f)] float missScale = 0.9f;        // 灰色になったとき、枠を小さくする(1 = 小さくしない)。仕様は 90%

    SwipeableRow swipe;

    void Awake()
    {
        if (gauge == null) gauge = GetComponentInChildren<BeatGauge>(true);
        swipe = GetComponent<SwipeableRow>();
    }

    void OnEnable()
    {
        if (gauge != null) gauge.Missed += GrayOut;
    }

    void OnDisable()
    {
        if (gauge != null) gauge.Missed -= GrayOut;
    }

    /// 行を灰色にして、スワイプできなくする(ゲージの放置のほか、スーパチャットのタップ失敗でも呼ばれる)
    public void GrayOut()
    {
        if (swipe != null) swipe.Lock();
        transform.localScale = new Vector3(missScale, missScale, 1f);   // その場で、少し小さく

        Graphic[] graphics = GetComponentsInChildren<Graphic>(true);
        for (int i = 0; i < graphics.Length; i++)
        {
            Graphic g = graphics[i];
            if (g.GetComponentInParent<GaugeArrowsView>() != null) continue;   // 矢印は、自分で灰色にする

            Color c = g.color;
            float luma = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
            float v = luma * missBrightness;
            g.color = new Color(v, v, v, c.a);
        }
    }
}
