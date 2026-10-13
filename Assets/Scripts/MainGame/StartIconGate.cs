using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 「中央のアイコンをタップしたら始まる」の待ち受け担当。
/// アイコンをゆらゆら脈打たせて見せ、タップされたらポンと消して、待ちを終える。
/// いつ呼ぶか・その後に何をするかは知らない(それは GameCountdown の仕事)。
/// ゲームの時間が止まっていても動くよう、動きは止まらない時間(unscaled)で動かす。
/// </summary>
public class StartIconGate : MonoBehaviour
{
    [SerializeField] Button iconButton;           // 画面中央のアイコン(Button + Image)
    [SerializeField] float pulseAmount = 0.08f;   // 脈打つ大きさ(0.08 = ±8%)
    [SerializeField] float pulseSpeed = 1.2f;     // 1秒あたりの脈打つ回数
    [SerializeField] float exitSeconds = 0.25f;   // タップ後に消えるまでの時間

    bool tapped;

    /// アイコンを出して、タップされるまで待つ(yield return で使う)
    public IEnumerator WaitForTap()
    {
        if (iconButton == null)
        {
            yield break;   // アイコン未設定なら、待たずにそのまま進む
        }

        Transform t = iconButton.transform;
        tapped = false;
        iconButton.gameObject.SetActive(true);
        iconButton.interactable = true;
        iconButton.onClick.AddListener(OnTapped);

        float time = 0f;
        while (!tapped)
        {
            time += Time.unscaledDeltaTime;
            float s = 1f + Mathf.Sin(time * pulseSpeed * Mathf.PI * 2f) * pulseAmount;
            t.localScale = new Vector3(s, s, 1f);
            yield return null;
        }

        iconButton.onClick.RemoveListener(OnTapped);
        iconButton.interactable = false;

        // 少しふくらんでから、小さくなって消える
        Vector3 from = t.localScale;
        float elapsed = 0f;
        while (elapsed < exitSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsed / exitSeconds);
            float s = 1f + Mathf.Sin(p * Mathf.PI) * 0.25f - p;   // 1.0 → 少し大きく → 0
            if (s < 0f)
            {
                s = 0f;
            }
            t.localScale = new Vector3(from.x * s, from.y * s, 1f);
            yield return null;
        }

        iconButton.gameObject.SetActive(false);
        t.localScale = Vector3.one;
    }

    void OnTapped()
    {
        tapped = true;
    }

    // シーンを抜けるときに、登録を外しておく
    void OnDestroy()
    {
        if (iconButton != null)
        {
            iconButton.onClick.RemoveListener(OnTapped);
        }
    }
}
