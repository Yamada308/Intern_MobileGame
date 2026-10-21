using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// カウントダウンの見た目担当。暗い背景と数字を出す・数字をポンと弾ませる・フェードして消すだけ。
/// いつ何を出すかは知らない(それは GameCountdown の仕事)。
/// ・画像で見せるとき: Number Image と Sprites(文字ごとの画像)を入れる。画像が登録されていない文字は、Number Text の文字で出る
/// ・文字で見せるとき: Number Text だけを入れる
/// ゲームの時間が止まっていても動くよう、アニメは止まらない時間(unscaled)で動かす。
/// </summary>
public class CountdownView : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] CanvasGroup group;      // 暗い背景と数字をまとめて包む CanvasGroup
    [SerializeField] TMP_Text numberText;    // 任意。文字で見せる(画像がない文字のときにも使う)

    [Header("画像で見せる(任意)")]
    [SerializeField] Image numberImage;
    [SerializeField] CountdownSpriteEntry[] sprites;   // 文字ごとの画像(3, 2, 1, START!)
    [SerializeField] float imageHeight = 0f;           // 0 以外なら、画像の高さをこの値にして、幅は画像の比率で決める(0 なら Image の大きさのまま)

    [Header("弾み")]
    [SerializeField] float popScale = 1.5f;  // 数字が出る瞬間の大きさ(1 = 通常)
    [SerializeField] float popSeconds = 0.25f;

    Coroutine popRoutine;
    float baseHeight = 240f;   // Image Height が 0 のときの、基準の高さ(シーンに置いたときの Image の高さ)

    void Awake()
    {
        if (numberImage != null && numberImage.rectTransform.sizeDelta.y > 0f)
        {
            baseHeight = numberImage.rectTransform.sizeDelta.y;
        }

        // 数字が出るまでは、画像を隠しておく(画像が空のまま、白い四角に見えるのを防ぐ)
        if (numberImage != null) numberImage.enabled = false;
    }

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

    /// 数字(または文字)を出して、ポンと弾ませる。画像が登録されていれば、画像で出す
    public void ShowText(string value)
    {
        CountdownSpriteEntry entry = FindEntry(value);
        Sprite sprite = null;
        if (entry != null) sprite = entry.sprite;
        Transform popTarget = null;

        if (numberImage != null)
        {
            numberImage.enabled = sprite != null;
            if (sprite != null)
            {
                numberImage.sprite = sprite;
                // 高さ = 基準の高さ × この画像の倍率(幅は画像の比率で決まる)
                float height = imageHeight;
                if (height <= 0f) height = baseHeight;
                height = height * entry.scale;
                float aspect = sprite.rect.width / sprite.rect.height;
                numberImage.rectTransform.sizeDelta = new Vector2(height * aspect, height);
                popTarget = numberImage.transform;
            }
        }

        if (numberText != null)
        {
            // 画像で見せているときは、文字を出さない
            if (sprite != null) numberText.text = "";
            else numberText.text = value;

            if (popTarget == null) popTarget = numberText.transform;
        }

        if (popTarget == null)
        {
            return;
        }

        if (popRoutine != null)
        {
            StopCoroutine(popRoutine);
            ResetScale();
        }
        popRoutine = StartCoroutine(Pop(popTarget));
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

    // 文字に合う画像の登録(なければ null)
    CountdownSpriteEntry FindEntry(string value)
    {
        if (sprites == null) return null;

        for (int i = 0; i < sprites.Length; i++)
        {
            CountdownSpriteEntry e = sprites[i];
            if (e == null || e.sprite == null) continue;
            if (e.key == value) return e;
        }
        return null;
    }

    // 弾みの途中で次が来たとき、大きさを元に戻す
    void ResetScale()
    {
        if (numberImage != null) numberImage.transform.localScale = Vector3.one;
        if (numberText != null) numberText.transform.localScale = Vector3.one;
    }

    IEnumerator Pop(Transform t)
    {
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
