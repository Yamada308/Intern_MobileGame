using System.Collections;
using UnityEngine;

/// <summary>
/// 縦画面用:下からスライドして出てくるチャットシート。
/// エディタで「表示した状態」の位置に置いておけば、
/// 非表示位置(画面の下)は自動計算される。
/// </summary>
public class BottomSheet : MonoBehaviour
{
    [SerializeField] RectTransform sheet;        // チャットパネル本体
    [SerializeField] GameObject dimmer;          // 任意:シートの裏の全画面ボタン(タップで閉じる用)
    [SerializeField] float duration = 0.25f;
    [SerializeField] bool startOpen = false;

    float shownY, hiddenY;
    Coroutine co;

    public bool IsOpen { get; private set; }

    void Start()
    {
        Canvas.ForceUpdateCanvases();
        shownY = sheet.anchoredPosition.y;
        hiddenY = shownY - sheet.rect.height;

        IsOpen = startOpen;
        SetY(startOpen ? shownY : hiddenY);
        if (dimmer) dimmer.SetActive(startOpen);
    }

    // ボタンのOnClickから呼ぶ
    public void Open()   { Move(true); }
    public void Close()  { Move(false); }
    public void Toggle() { Move(!IsOpen); }

    void Move(bool open)
    {
        IsOpen = open;
        if (dimmer) dimmer.SetActive(open);
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(Slide(open ? shownY : hiddenY));
    }

    IEnumerator Slide(float to)
    {
        float from = sheet.anchoredPosition.y;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            SetY(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration)));
            yield return null;
        }
        SetY(to);
    }

    void SetY(float y)
    {
        var p = sheet.anchoredPosition;
        p.y = y;
        sheet.anchoredPosition = p;
    }
}
