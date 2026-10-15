using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 画面のタップを受け取って知らせるだけの担当(画面いっぱいの Image に付ける。Image の Raycast Target を ON にしておく)。
/// 押された瞬間に Tapped を呼ぶ。タップのあとに何をするかは決めない。
/// </summary>
public class TapReceiver : MonoBehaviour, IPointerDownHandler
{
    public event Action Tapped;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (Tapped != null) Tapped();
    }
}
