using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 画面を、一瞬だけ色で光らせる担当(失敗の赤、成功の緑など)。
/// 画面いっぱいの Image を Image 欄に入れておき、Play() を呼ぶ。
/// いつ光らせるかは知らない。ゲームの時間が止まっていても動く。
/// </summary>
public class FlashOverlay : MonoBehaviour
{
    [SerializeField] Image image;                                       // 画面いっぱいの Image(Raycast Target は OFF)
    [SerializeField] Color color = new Color(1f, 0.15f, 0.15f, 1f);     // 光る色(赤)
    [SerializeField, Range(0f, 1f)] float peakAlpha = 0.35f;            // いちばん濃いときの濃さ
    [SerializeField] float fadeInSeconds = 0.05f;                       // 光り始めるまで(秒)
    [SerializeField] float fadeOutSeconds = 0.3f;                       // 消えるまで(秒)

    Coroutine running;

    void Awake()
    {
        SetAlpha(0f);
    }

    /// 光らせる(光っている最中に呼ぶと、光り直す)
    public void Play()
    {
        if (image == null)
        {
            return;
        }
        if (running != null)
        {
            StopCoroutine(running);
        }
        running = StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        float elapsed = 0f;
        while (elapsed < fadeInSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            SetAlpha(peakAlpha * Mathf.Clamp01(elapsed / fadeInSeconds));
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < fadeOutSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            SetAlpha(peakAlpha * (1f - Mathf.Clamp01(elapsed / fadeOutSeconds)));
            yield return null;
        }

        SetAlpha(0f);
        running = null;
    }

    void SetAlpha(float alpha)
    {
        if (image == null)
        {
            return;
        }
        Color c = color;
        c.a = alpha;
        image.color = c;
    }
}
