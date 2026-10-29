using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// スーパーチャットの行へのタップ(指が触れた瞬間)を、SuperChatRow に渡す担当(ChatRow の Prefab のルートに付ける)。
/// ルールは知らない。リズムゲームなので、指を離すのを待たず、触れた瞬間を使う。
/// </summary>
[RequireComponent(typeof(SuperChatRow))]
public class SuperChatTapInput : MonoBehaviour, IPointerDownHandler
{
    SuperChatRow row;

    void Awake()
    {
        row = GetComponent<SuperChatRow>();
    }

    public void OnPointerDown(PointerEventData e)
    {
        row.OnTap();
    }
}
