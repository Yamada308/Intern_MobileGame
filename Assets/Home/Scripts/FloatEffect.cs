using UnityEngine;

public class FloatEffect : MonoBehaviour
{
    [Header("基本のゆらゆら")]
    [Tooltip("揺れの大きさ")]
    public float waveAmplitude = 20f;
    [Tooltip("揺れる速さ")]
    public float waveFrequency = 2f;
    [Tooltip("揺れる方向")]
    public Vector2 waveDirection = new Vector2(-1f, 1f).normalized;

    [Header("追加のゆらゆら（上下）")]
    [Tooltip("上下の揺れの大きさ")]
    public float verticalAmplitude = 10f;
    [Tooltip("上下の揺れの速さ")]
    public float verticalFrequency = 3f;

    private RectTransform rectTransform;
    private Vector2 startPosition; // 最初にいた基準の位置
    private float randomOffset1;   // 個体差用のオフセット1
    private float randomOffset2;   // 個体差用のオフセット2

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (rectTransform != null)
        {
            startPosition = rectTransform.anchoredPosition;
        }
        else
        {
            startPosition = transform.localPosition;
        }

        // オブジェクトごとに揺れのタイミングがバラバラになるようにランダム値を設定
        randomOffset1 = Random.Range(0f, 100f);
        randomOffset2 = Random.Range(0f, 100f);
    }

    void Update()
    {
        // 1. 基本の斜め方向の揺れ計算
        float wave1 = Mathf.Sin((Time.time + randomOffset1) * waveFrequency) * waveAmplitude;
        Vector2 offset1 = waveDirection * wave1;

        // 2. 追加の上下方向の揺れ計算
        float wave2 = Mathf.Sin((Time.time + randomOffset2) * verticalFrequency) * verticalAmplitude;
        Vector2 offset2 = new Vector2(0f, wave2);

        // 3. 2つの揺れを合算して基準位置に足す
        Vector2 totalOffset = offset1 + offset2;

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = startPosition + totalOffset;
        }
        else
        {
            transform.localPosition = startPosition + totalOffset;
        }
    }
}