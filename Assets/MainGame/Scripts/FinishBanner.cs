using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 時間切れの瞬間に、「配信終了!」を画面に出す担当(ゲームのシーンに置く)。
/// 背景を少し暗くして、画像(または文字)をポンと弾ませて出す。出ている間は下のスワイプを受け付けない。
/// いつシーンを移るかは知らない(それは SceneChanger の仕事。移るまでの待ちを、この演出より長くしておく)。
/// ・画像で見せるとき: Banner Image に Image を、Banner Sprite に画像を入れる。Stamp(StampPop)をつなぐと、スタンプを押すように出る
/// ・画像を入れないとき: Fallback Text の文字で出す
/// 注意: この部品は、Group で包む物(背景と画像)とは別のオブジェクトに付けること(見た目を消しても動き続けるため)。
/// ゲームの時間が止まっていても動くよう、アニメは止まらない時間(unscaled)で動かす。
/// </summary>
public class FinishBanner : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] GameTimeLimit timeLimit;
    [SerializeField] CanvasGroup group;       // 暗い背景と画像(文字)をまとめて包む CanvasGroup

    [Header("画像で見せる(任意)")]
    [SerializeField] Image bannerImage;
    [SerializeField] Sprite bannerSprite;     // 「配信終了!」の画像
    [SerializeField] float imageHeight = 0f;  // 0 以外なら、画像の高さをこの値にして、幅は画像の比率で決める(0 なら Image の大きさのまま)

    [Header("スタンプで押す(任意)")]
    [SerializeField] StampPop stamp;            // Banner Image と同じオブジェクトに付けた StampPop。つなぐと、画像をスタンプのように押して出す
    [SerializeField] ScreenShake shake;         // 任意。着地の瞬間に画面を揺らす
    [SerializeField] float shakePower = 1.5f;   // 揺れの強さの倍率
    [SerializeField] int landVibrateMs = 60;    // 着地の瞬間の振動(ミリ秒。0 なら振動しない)

    [Header("文字で見せる(画像を入れないとき)")]
    [SerializeField] TMP_Text fallbackText;
    [SerializeField] string message = "配信終了!";

    [Header("動き")]
    [SerializeField] float fadeInSeconds = 0.2f;   // 背景が暗くなるまでの時間
    [SerializeField] float popScale = 1.8f;        // 出る瞬間の大きさ(1 = 通常)
    [SerializeField] float popSeconds = 0.35f;

    void Awake()
    {
        Hide();
    }

    void OnEnable()
    {
        if (timeLimit != null) timeLimit.Finished += Play;
    }

    void OnDisable()
    {
        if (timeLimit != null) timeLimit.Finished -= Play;
    }

    /// 「配信終了!」を出す(ボタンで途中終了するときは、直接呼んでもよい)
    public void Play()
    {
        if (group == null)
        {
            Debug.LogWarning("FinishBanner: Group が未登録なので、「配信終了!」を出せません。", this);
            return;
        }

        StopAllCoroutines();
        StartCoroutine(Run());
    }

    // 見えない・触れない状態にしておく
    void Hide()
    {
        if (group == null) return;

        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;
    }

    IEnumerator Run()
    {
        Transform target = Prepare();

        // 下のスワイプを受け付けなくして、背景を暗くする
        group.blocksRaycasts = true;

        float elapsed = 0f;
        while (elapsed < fadeInSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(elapsed / fadeInSeconds);
            yield return null;
        }
        group.alpha = 1f;

        // スタンプがあれば、画像を押して出す
        if (stamp != null && bannerImage != null && bannerImage.enabled)
        {
            yield return StartCoroutine(stamp.Play(OnLanded));
            yield break;
        }

        // 画像(文字)をポンと弾ませる
        if (target == null) yield break;

        elapsed = 0f;
        while (elapsed < popSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsed / popSeconds);
            float eased = 1f - (1f - p) * (1f - p);   // 最初は速く、最後はゆっくり
            float scale = Mathf.Lerp(popScale, 1f, eased);
            target.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        target.localScale = Vector3.one;
    }

    // スタンプが着地した瞬間(画面を揺らして、振動させる)
    void OnLanded()
    {
        if (shake != null && shakePower > 0f) shake.Play(shakePower);
        HapticFeedback.Vibrate(landVibrateMs);
    }

    // 画像か文字を用意して、弾ませる対象を返す
    Transform Prepare()
    {
        if (bannerSprite != null && bannerImage == null)
        {
            Debug.LogWarning("FinishBanner: Banner Sprite はありますが、Banner Image が未登録なので、画像が出ません。", this);
        }

        bool useImage = bannerImage != null && bannerSprite != null;

        if (bannerImage != null)
        {
            bannerImage.enabled = useImage;
            if (useImage)
            {
                bannerImage.sprite = bannerSprite;
                if (imageHeight > 0f)
                {
                    float aspect = bannerSprite.rect.width / bannerSprite.rect.height;
                    bannerImage.rectTransform.sizeDelta = new Vector2(imageHeight * aspect, imageHeight);
                }
            }
        }

        if (fallbackText != null)
        {
            fallbackText.enabled = !useImage;
            fallbackText.text = message;
        }

        // スタンプは、押されるまで見えないようにしておく
        if (stamp != null && useImage) stamp.Hide();

        if (useImage) return bannerImage.transform;
        if (fallbackText != null) return fallbackText.transform;
        return null;
    }
}
