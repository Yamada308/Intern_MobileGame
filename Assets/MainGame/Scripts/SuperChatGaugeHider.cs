using UnityEngine;

/// <summary>
/// スーパーチャットのとき、ゲージの矢印を見えなくする担当(ChatRow の Prefab に付ける)。
/// ゲージ(BeatGauge)そのものは動かし続ける(4つのランプと判定の時刻に使うため)。見えなくするだけ。
/// 通常のコメントでは、何もしない。
/// </summary>
[RequireComponent(typeof(SuperChatRow))]
public class SuperChatGaugeHider : MonoBehaviour
{
    [SerializeField] BeatGauge gauge;   // 空なら、子から自動で探す

    SuperChatRow row;

    void Awake()
    {
        row = GetComponent<SuperChatRow>();
        if (gauge == null) gauge = GetComponentInChildren<BeatGauge>(true);
    }

    void OnEnable()
    {
        row.Activated += Hide;
    }

    void OnDisable()
    {
        row.Activated -= Hide;
    }

    void Hide()
    {
        if (gauge == null) return;

        // 矢印の絵は、ゲージが始まるたびに作り直されるので、ゲージの枠ごと透明にする(ゲージ自体は止めない)
        CanvasGroup group = gauge.GetComponent<CanvasGroup>();
        if (group == null) group = gauge.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }
}
