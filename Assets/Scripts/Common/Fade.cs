using UnityEngine;
using System.Collections;
using UnityEngine.UI; // Imageを使うために必要

public class Fade : MonoBehaviour
{
    // 外部から読み取れるようにシングルトンパターン
    public static Fade Instance { get; private set; }

    [SerializeField][Header("フェード中ほかのボタンが押せないようにガード")] private GameObject barrierPrefab;

    [SerializeField][Header("フェードで使用する白丸プレハブ (Assets/Prefab/Fade/FadeCircle)")] private GameObject circlePrefab;

    [SerializeField][Header("フェードインにかかる時間（秒）")] private float fadeInTime = 0.4f;
    [SerializeField][Header("フェードアウトにかかる時間（秒）")] private float fadeOutTime = 0.5f;

    private GameObject fadeCircle;     // 生成した丸のオブジェクト
    private RectTransform circleRect;   // 丸のRectTransform
    private Coroutine currentRoutine;

    // 外部からフェードアウトの時間を取得できるようにする（ChangeScene等で使用）
    public float FadeTime => fadeOutTime;

    // 最初はフェードイン完了済みにしておく
    public bool IsFadeInComplete { get; private set; } = true;

    // 現在フェード処理の真っ最中かどうかを取得できるプロパティ ---
    public bool IsFading { get; private set; } = false;

    private void Awake()
    {
        // シングルトンの重複防止と破棄設定
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // シーンが切り替わっても消えないようにする
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // 起動時に1つだけ生成してサイズを0にしておく
        CreateFadeCircle();
    }

    /// <summary>
    /// フェード用の丸を生成し、初期位置とサイズを設定する
    /// </summary>
    private void CreateFadeCircle()
    {
        // すでに生成済みの場合は何もしない
        if (fadeCircle != null) return;

        if (circlePrefab != null)
        {
            // このオブジェクトの子としてプレハブを生成する
            fadeCircle = Instantiate(circlePrefab, transform);

            // UIを取得して、位置を中央、サイズを0にする
            circleRect = fadeCircle.GetComponent<RectTransform>();
            if (circleRect != null)
            {
                circleRect.anchoredPosition = Vector2.zero; // 中央に配置
                circleRect.localScale = Vector3.zero;        // 最初はサイズ0で非表示
            }

            if (barrierPrefab != null)
            {
                barrierPrefab.SetActive(false);
            }
        }
        else
        {
            Debug.LogWarning("FadeCircle のプレハブがアタッチされていません！");
        }
    }

    /// <summary>
    /// 白丸の透明度を瞬時に変更する
    /// </summary>
    public void SetFadeAlpha(float alpha)
    {
        if (fadeCircle != null)
        {
            Image img = fadeCircle.GetComponent<Image>();
            if (img != null)
            {
                Color col = img.color;
                col.a = alpha;
                img.color = col;
            }
        }
    }

    /// <summary>
    /// フェードインの処理
    /// </summary>
    public void FadeIn()
    {
        if (circleRect == null) return;

        SetFadeAlpha(1.0f);

        if (barrierPrefab != null)
        {
            barrierPrefab.SetActive(false);
        }

        if (currentRoutine != null) StopCoroutine(currentRoutine);

        // フェードインが始まった瞬間に未完了にし、フェード中にする
        IsFadeInComplete = false;
        IsFading = true;

        // フェードインの時間を渡して実行（isFadeIn = true を渡す）
        currentRoutine = StartCoroutine(FadeRoutine(1.0f, 0.0f, fadeInTime, true));
    }

    /// <summary>
    /// フェードアウトの処理
    /// </summary>
    public void FadeOut()
    {
        if (circleRect == null) return;

        SetFadeAlpha(1.0f);

        if (currentRoutine != null) StopCoroutine(currentRoutine);

        if (barrierPrefab != null)
        {
            barrierPrefab.SetActive(true);
        }

        // フェードアウトが始まった瞬間に未完了にし、フェード中にする
        IsFadeInComplete = false;
        IsFading = true;

        // フェードアウトの時間を渡して実行（isFadeIn = false を渡す）
        currentRoutine = StartCoroutine(FadeRoutine(0.0f, 1.0f, fadeOutTime, false));
    }

    /// <summary>
    /// アニメーションのコルーチン
    /// </summary>
    private IEnumerator FadeRoutine(float startScale, float endScale, float duration, bool isFadeIn)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);

            float currentScale = Mathf.Lerp(startScale, endScale, t);
            circleRect.localScale = new Vector3(currentScale, currentScale, 50f);

            yield return null;
        }

        // 最終的な値を確実に適用
        circleRect.localScale = new Vector3(endScale, endScale, 1f);

        // フェード処理が終了したため、フェード中フラグを下ろす
        IsFading = false;

        // もし今回実行したのが「フェードイン」だったら、完了フラグを true にする
        if (isFadeIn)
        {
            IsFadeInComplete = true;
        }
    }
}