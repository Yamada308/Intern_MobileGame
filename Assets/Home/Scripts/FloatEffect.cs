using UnityEngine;

public class FloatEffect : MonoBehaviour
{
    [Header("移動の設定")]
    [Tooltip("全体の移動スピード")]
    public float moveSpeed = 50f;

    [Tooltip("移動の基準方向")]
    public Vector2 direction = new Vector2(-1f, 1f).normalized;

    [Header("ゆらゆら設定")]
    public float waveAmplitude = 20f;

    [Header("ゆらゆらの速さ")]
    public float waveFrequency = 2f;

    private RectTransform rectTransform;
    private float randomOffset;    // ランダムな個体差をつけるためのオフセット

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        // 各オブジェクトごとに揺れのタイミングをバラバラに
        randomOffset = Random.Range(0f, 100f);
    }

    void Update()
    {
        // 基準となる斜め上への直線移動ベクトル
        Vector2 mainMove = direction * (moveSpeed * Time.deltaTime);

        // 移動方向に直交する方向を計算し、sin波を加える
        Vector2 perpendicularDir = new Vector2(-direction.y, direction.x);

        // sin波で左右にゆらゆらする計算
        float wave = Mathf.Sin((Time.time + randomOffset) * waveFrequency) * waveAmplitude * Time.deltaTime;
        Vector2 waveMove = perpendicularDir * wave;

        // 座標更新
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition += mainMove + waveMove;
        }
        else
        {
            transform.position += (Vector3)(mainMove + waveMove);
        }
    }
}