using System.Collections;
using UnityEngine;

/// <summary>
/// スーパーチャットを獲得できたとき、その行をぽんと広げながら消す担当(ChatRow の Prefab に付ける)。
/// 場所をあけたままにするかは、SwipeableRow の Keep Slot(波の担当が決める)に合わせる。
/// 大きなエフェクトを出すのは SuperChatEffectPlayer。点数は知らない。
/// </summary>
[RequireComponent(typeof(SuperChatRow))]
public class SuperChatVanish : MonoBehaviour
{
    [SerializeField] float seconds = 0.2f;
    [SerializeField] float endScale = 1.15f;

    SuperChatRow row;
    CanvasGroup group;
    SwipeableRow swipe;

    void Awake()
    {
        row = GetComponent<SuperChatRow>();
        swipe = GetComponent<SwipeableRow>();
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        row.Succeeded += OnSucceeded;
    }

    void OnDisable()
    {
        row.Succeeded -= OnSucceeded;
    }

    void OnSucceeded(SuperChatRow r, int yen, TimingGrade grade)
    {
        StartCoroutine(Vanish());
    }

    IEnumerator Vanish()
    {
        group.blocksRaycasts = false;

        float t = 0f;
        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / seconds);
            float s = Mathf.Lerp(1f, endScale, k);
            transform.localScale = new Vector3(s, s, 1f);
            group.alpha = 1f - k;
            yield return null;
        }

        group.alpha = 0f;
        bool keepSlot = swipe != null && swipe.KeepSlot;
        if (keepSlot) yield break;   // 場所はあけたまま。波の入れ替えでまとめて消える

        Destroy(gameObject);
    }
}
