using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// カウントダウンの見た目担当。暗い背景と数字を出す・数字をポンと弾ませる・フェードして消すだけ。
/// いつ何を出すかは知らない(それは GameCountdown の仕事)。
/// ゲームの時間が止まっていても動くよう、アニメは止まらない時間(unscaled)で動かす。
/// </summary>
public class CountdownView : MonoBehaviour
{
    [SerializeField] CanvasGroup group;      // 暗い背景と数字をまとめて包む CanvasGroup
    [SerializeField] TMP_Text numberText;
    [SerializeField] float popScale = 1.5f;  // 数字が出る瞬間の大きさ(1 = 通常)
    [SerializeField] float popSeconds = 0.25f;

    Coroutine popRoutine;

    /// 画面を覆って表示する(下のスワイプも受け付けなくなる)
    public void Show()
    {
        if (group == null)
        {
            return;
        }
        group.gameObject.SetActive(true);
        group.alpha = 1f;
        group.blocksRaycasts = true;
    }

    /// 数字(または文字)を出して、ポンと弾ませる
    public void ShowText(string value)
    {
        if (numberText == null)
        {
            return;
        }
        numberText.text = value;

        if (popRoutine != null)
        {
            StopCoroutine(popRoutine);
        }
        popRoutine = StartCoroutine(Pop());
    }

    /// 下のスワイプを受け付けるようにする(見た目はそのまま)
    public void ReleaseInput()
    {
        if (group != null)
        {
            group.blocksRaycasts = false;
        }
    }

    /// 少しずつ透明にして、消す
    public IEnumerator FadeOut(float seconds)
    {
        if (group == null)
        {
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < seconds)
        {
            elapsed += Time.unscaledDeltaTime;
            group.alpha = 1f - Mathf.Clamp01(elapsed / seconds);
            yield return null;
        }
        group.alpha = 0f;
        group.gameObject.SetActive(false);
    }

    IEnumerator Pop()
    {
        Transform t = numberText.transform;
        float elapsed = 0f;
        while (elapsed < popSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsed / popSeconds);
            float eased = 1f - (1f - p) * (1f - p);   // 最初は速く、最後はゆっくり
            float scale = Mathf.Lerp(popScale, 1f, eased);
            t.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        t.localScale = Vector3.one;
        popRoutine = null;
    }
}
