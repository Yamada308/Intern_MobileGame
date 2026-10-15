using System.Collections;
using UnityEngine;

// CanvasGroup の透明度を、今の値から指定の値までなめらかに変える(ゲームの時間が止まっていても動く)
public static class UiFader
{
    public static IEnumerator Fade(CanvasGroup group, float target, float seconds)
    {
        float start = group.alpha;
        if (seconds <= 0f)
        {
            group.alpha = target;
            yield break;
        }

        float time = 0f;
        while (time < seconds)
        {
            time += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(start, target, Mathf.Clamp01(time / seconds));
            yield return null;
        }
        group.alpha = target;
    }
}
