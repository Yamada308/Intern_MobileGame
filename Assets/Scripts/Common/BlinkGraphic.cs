using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 指定した画像(または文字)を点滅させるだけの担当。
/// Image でも TMP のテキストでも使える(Graphic を継承しているもの)。
/// ・スクリプトを ON にすると点滅、OFF にすると止まって元の透明度に戻る
/// ・ゲームの時間が止まっていても点滅するよう、止まらない時間(unscaled)で動かす
/// </summary>
public class BlinkGraphic : MonoBehaviour
{
    [SerializeField] Graphic target;                       // 点滅させる画像。空なら、このオブジェクト自身
    [SerializeField, Range(0f, 1f)] float minAlpha = 0.2f; // いちばん薄いとき(0 = 完全に透明)
    [SerializeField, Range(0f, 1f)] float maxAlpha = 1f;   // いちばん濃いとき
    [SerializeField] float cyclesPerSecond = 1f;           // 1秒に何回点滅するか
    [SerializeField] bool smooth = true;                   // ON = ふわっと / OFF = パッと切り替わる

    float originalAlpha;
    float time;

    void Awake()
    {
        if (target == null)
        {
            target = GetComponent<Graphic>();
        }
    }

    void OnEnable()
    {
        if (target == null)
        {
            return;
        }
        originalAlpha = target.color.a;
        time = 0f;
    }

    // 止めたときは、元の透明度に戻す
    void OnDisable()
    {
        SetAlpha(originalAlpha);
    }

    void Update()
    {
        if (target == null)
        {
            return;
        }

        time += Time.unscaledDeltaTime;
        float t;

        if (smooth)
        {
            // 薄いところから始まって、sin 波でなめらかに往復する(0 → 1 → 0)
            t = (Mathf.Sin(time * cyclesPerSecond * Mathf.PI * 2f - Mathf.PI * 0.5f) + 1f) * 0.5f;
        }
        else
        {
            // 前半は濃く、後半は薄く、パッと切り替える
            float phase = Mathf.Repeat(time * cyclesPerSecond, 1f);
            t = 0f;
            if (phase < 0.5f)
            {
                t = 1f;
            }
        }

        SetAlpha(Mathf.Lerp(minAlpha, maxAlpha, t));
    }

    void SetAlpha(float alpha)
    {
        if (target == null)
        {
            return;
        }
        Color c = target.color;
        c.a = alpha;
        target.color = c;
    }
}
