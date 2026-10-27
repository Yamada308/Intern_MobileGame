using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 判定の結果(天晴・上々・無念)を、画像か文字で少しのあいだ出す担当。
/// SwipeJudge の GradeJudged を聞いて、結果ごとの画像(なければ文字)に切り替える。点数の計算は知らない。
/// 画像: 各結果の Sprite を入れると画像で出る。空の結果は、文字で出る(画像ができるまでの代わり)。
/// 画像の Image と文字の Text は、どちらか片方だけつないでもよい。
/// </summary>
public class TimingGradeView : MonoBehaviour
{
    [Serializable]
    class GradeLook
    {
        public Sprite sprite;     // 画像(空なら文字で出る)
        public string label;      // 文字
        public Color textColor = Color.white;
    }

    [Header("つなぐもの")]
    [SerializeField] SwipeJudge judge;
    [SerializeField] Image image;      // 画像で出すとき用(任意)
    [SerializeField] TMP_Text text;    // 文字で出すとき用(任意)

    [Header("見た目")]
    [SerializeField] GradeLook appare = new GradeLook { label = "天晴", textColor = new Color(1f, 0.85f, 0.3f, 1f) };
    [SerializeField] GradeLook joujou = new GradeLook { label = "上々", textColor = new Color(0.5f, 0.9f, 1f, 1f) };
    [SerializeField] GradeLook munen = new GradeLook { label = "無念", textColor = new Color(0.7f, 0.7f, 0.75f, 1f) };
    [SerializeField] bool imageNativeSize = true;   // ON: 画像を、元の大きさで出す
    [SerializeField] float imageScale = 0.5f;       // 元の大きさに掛ける倍率(0.5 = 半分)。大きすぎるときは小さくする

    [Header("動き(ハンコが押される感じ)")]
    [SerializeField] float showDelaySeconds = 0f;   // スワイプしてから出るまでの待ち(秒)。0 ならすぐ
    [SerializeField] float dropHeight = 60f;        // 出る前に、どれだけ上にいるか(キャンバス単位)
    [SerializeField] float dropSeconds = 0.12f;     // 落ちて、押されるまでの時間
    [SerializeField] float startScale = 1.6f;       // 落ち始めの大きさ(押される瞬間に 1 になる)
    [SerializeField] float bounceScale = 1.12f;     // 押された瞬間に、少しだけ膨らんで戻る大きさ
    [SerializeField] float bounceSeconds = 0.08f;
    [SerializeField] float holdSeconds = 0.5f;
    [SerializeField] float fadeSeconds = 0.25f;

    Coroutine running;
    RectTransform shown;   // 動かす対象(画像で出すときは画像、文字のときは文字)
    Vector2 restPosition;  // 押されたときの位置(Inspector で置いた場所)

    void Awake()
    {
        HideAll();
    }

    void OnEnable()
    {
        if (judge != null) judge.GradeJudged += Show;
    }

    void OnDisable()
    {
        if (judge != null) judge.GradeJudged -= Show;
    }

    void Show(TimingGrade grade)
    {
        GradeLook look = munen;
        if (grade == TimingGrade.Appare) look = appare;
        else if (grade == TimingGrade.Joujou) look = joujou;

        HideAll();

        bool useImage = image != null && look.sprite != null;
        if (useImage)
        {
            image.sprite = look.sprite;
            if (imageNativeSize)
            {
                image.SetNativeSize();
                float scale = imageScale;
                if (scale <= 0f) scale = 1f;
                image.rectTransform.sizeDelta = image.rectTransform.sizeDelta * scale;
            }
            image.enabled = true;
            shown = image.rectTransform;
        }
        else if (text != null)
        {
            text.text = look.label;
            text.color = look.textColor;
            shown = text.rectTransform;
        }
        else
        {
            return;
        }

        if (running != null)
        {
            StopCoroutine(running);
            if (shown != null) shown.anchoredPosition = restPosition;   // 途中で次が来たとき、置き場所がずれていかないように
        }
        running = StartCoroutine(Play());
    }

    IEnumerator Play()
    {
        // 置き場所は、出し始める前の位置(前の演出で動いたまま、にならないよう、毎回戻してから測る)
        restPosition = shown.anchoredPosition;
        SetAlpha(0f);
        shown.localScale = Vector3.one * startScale;
        shown.anchoredPosition = restPosition + new Vector2(0f, dropHeight);

        if (showDelaySeconds > 0f) yield return new WaitForSecondsRealtime(showDelaySeconds);

        // 上から落ちて、押される
        float elapsed = 0f;
        float drop = Mathf.Max(0.01f, dropSeconds);
        while (elapsed < drop)
        {
            elapsed += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(elapsed / drop);
            float eased = k * k;   // だんだん速く落ちる
            shown.anchoredPosition = restPosition + new Vector2(0f, dropHeight * (1f - eased));
            float s = Mathf.Lerp(startScale, 1f, eased);
            shown.localScale = new Vector3(s, s, 1f);
            SetAlpha(Mathf.Clamp01(k * 2f));
            yield return null;
        }
        shown.anchoredPosition = restPosition;
        SetAlpha(1f);

        // 押された瞬間に、少し膨らんで戻る
        elapsed = 0f;
        float bounce = Mathf.Max(0.01f, bounceSeconds);
        while (elapsed < bounce)
        {
            elapsed += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(elapsed / bounce);
            float s = Mathf.Lerp(bounceScale, 1f, k);
            shown.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        shown.localScale = Vector3.one;

        yield return new WaitForSecondsRealtime(holdSeconds);

        elapsed = 0f;
        while (elapsed < fadeSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            SetAlpha(1f - Mathf.Clamp01(elapsed / fadeSeconds));
            yield return null;
        }

        HideAll();
        running = null;
    }

    void SetAlpha(float a)
    {
        if (image != null && image.enabled)
        {
            Color c = image.color;
            c.a = a;
            image.color = c;
        }
        if (text != null && text.text.Length > 0) text.alpha = a;
    }

    void HideAll()
    {
        if (image != null)
        {
            image.enabled = false;
            Color c = image.color;
            c.a = 1f;
            image.color = c;
        }
        if (text != null) text.text = "";
    }
}
