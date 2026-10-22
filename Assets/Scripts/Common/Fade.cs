using UnityEngine;
using System.Collections;
using UnityEngine.UI; // Imageを使うために必要

public class Fade : MonoBehaviour
{
    // 外部から読み取れるようにシングルトンパターン
    public static Fade Instance { get; private set; }

    [SerializeField][Header("フェードで使用する白丸プレハブ (Assets/Prefab/Fade/FadeCircle)")] private GameObject circlePrefab;

    [SerializeField][Header("フェードにかかる時間（秒）")] private float fadeTime = 0.5f;

    private GameObject fadeCircle;     // 生成した丸のオブジェクト
    private RectTransform circleRect;   // 丸のRectTransform
    private Coroutine currentRoutine;

    public float FadeTime => fadeTime;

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
        }
        else
        {
            Debug.LogWarning("FadeCircle のプレハブがアタッチされていません！");
        }
    }

    /// <summary>
    /// 白丸の透明度（アルファ値）を瞬時に変更する
    /// alpha: 1.0で真っ白、0.0で完全透明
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
    /// フェードインの処理（画面が開く・明るくなる）
    /// </summary>
    public void FadeIn()
    {
        // 丸のRectTransformがまだ生成されていなければ、エラーを防ぐためにここで処理を中断する
        if (circleRect == null) return;

        // フェードインする直前にアルファ値を確実に1.0（不透明）に戻しておく
        SetFadeAlpha(1.0f);

        // もし現在動いている別のフェードアニメーションがあればそれを停止する
        if (currentRoutine != null) StopCoroutine(currentRoutine);

        // サイズ1の状態から0へ縮小させるアニメーションのコルーチンを開始する
        currentRoutine = StartCoroutine(FadeRoutine(1.0f, 0.0f));
    }

    /// <summary>
    /// フェードアウトの処理（画面が暗くなる・シーン切り替え前など）
    /// </summary>
    public void FadeOut()
    {
        // 丸のRectTransformがなければ、エラーを防ぐためにここで処理を中断する
        if (circleRect == null) return;

        // フェードアウト時はしっかり見えるようにアルファ値を1.0にしておく
        SetFadeAlpha(1.0f);

        // 現在動いている別のフェードアニメーションがあれば、競合を防ぐために停止する
        if (currentRoutine != null) StopCoroutine(currentRoutine);

        // サイズ0の状態から1へ拡大させるアニメーションのコルーチンを開始する
        currentRoutine = StartCoroutine(FadeRoutine(0.0f, 1.0f));
    }

    private IEnumerator FadeRoutine(float startScale, float endScale)
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsedTime / fadeTime);

            float currentScale = Mathf.Lerp(startScale, endScale, t);
            circleRect.localScale = new Vector3(currentScale, currentScale, 50f);

            yield return null;
        }

        // 最終的な値を確実に適用
        circleRect.localScale = new Vector3(endScale, endScale, 1f);
    }
}