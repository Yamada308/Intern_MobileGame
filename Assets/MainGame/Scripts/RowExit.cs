using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 入れ替えのとき、残っていた行(灰色の行)を、その場から動かして消す担当(ChatRow に自動で付く)。
/// 行はレイアウトの対象から外れるので、その場の位置のまま左へ流れて消える(新しい行の並びは邪魔しない)。
/// すでに見えない行(スワイプで消えた行)は、動かさずにすぐ消える。
/// </summary>
public class RowExit : MonoBehaviour
{
    [SerializeField] float seconds = 0.25f;
    [SerializeField] float travel = 400f;   // 左へ動く量(キャンバス単位)

    public void Play()
    {
        CanvasGroup group = GetComponent<CanvasGroup>();
        if (group == null || group.alpha < 0.01f)
        {
            Destroy(gameObject);
            return;
        }

        // レイアウトから外す(今の位置のまま残る)
        LayoutElement element = GetComponent<LayoutElement>();
        if (element == null) element = gameObject.AddComponent<LayoutElement>();
        element.ignoreLayout = true;

        group.blocksRaycasts = false;
        StartCoroutine(Run(group));
    }

    IEnumerator Run(CanvasGroup group)
    {
        RectTransform rect = (RectTransform)transform;
        Vector2 from = rect.anchoredPosition;
        float t = 0f;
        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / seconds);
            rect.anchoredPosition = from + new Vector2(-travel * k, 0f);
            group.alpha = 1f - k;
            yield return null;
        }
        Destroy(gameObject);
    }
}
