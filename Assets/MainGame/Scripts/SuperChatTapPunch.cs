using System.Collections;
using UnityEngine;

/// <summary>
/// スーパーチャットの行を、タップされるたびに、ぽんと膨らませる担当(ChatRow の Prefab に付ける)。
/// 回数が進むほど、少し大きく膨らむ(1・2回目の「状態変化」)。3回目は、消える演出(SuperChatVanish)に任せる。
/// </summary>
[RequireComponent(typeof(SuperChatRow))]
public class SuperChatTapPunch : MonoBehaviour
{
    [SerializeField] float[] punchScales = { 1.05f, 1.09f };   // 1回目、2回目の膨らみ
    [SerializeField] float seconds = 0.12f;                   // 元の大きさに戻るまで

    SuperChatRow row;
    Coroutine co;

    void Awake()
    {
        row = GetComponent<SuperChatRow>();
    }

    void OnEnable()
    {
        row.TapAccepted += OnTap;
    }

    void OnDisable()
    {
        row.TapAccepted -= OnTap;
    }

    void OnTap(int index, TimingGrade grade)
    {
        int i = index - 1;
        if (i < 0 || i >= punchScales.Length) return;   // 最後のタップは、何もしない

        if (co != null) StopCoroutine(co);
        co = StartCoroutine(Punch(punchScales[i]));
    }

    IEnumerator Punch(float peak)
    {
        float t = 0f;
        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / seconds);
            float s = Mathf.Lerp(peak, 1f, k);
            transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        transform.localScale = Vector3.one;
        co = null;
    }
}
