using UnityEngine;
using UnityEngine.UI; // Imageコンポーネントを使用するために必要

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(RectTransform))]
public class RainbowRotateImage : MonoBehaviour
{
    [SerializeField][Header("移動スピード")] private float moveSpeed = 1500f;
    [SerializeField][Header("回転スピード（オイラー角）")] private Vector3 rotateSpeed = new Vector3(0, 0, -400f);

    [Header("当たり判定の半径（ピクセル）")]
    public float collisionRadius = 100f;

    [Header("レインボーの設定")]
    [SerializeField][Header("虹色がループするスピード")] private float rainbowSpeed = 0.5f; // ここで色変えスピードを調整できる
    [SerializeField][Header("一番最初の始まりの色")] private Color startColor = Color.red;    // ここで最初の色を選べる

    [Header("パステル調の調整")]
    /*[SerializeField, Range(0f, 1f)][Header("彩度（低いほどパステル調・淡くなる）")]*/ private float pastelSaturation = 0.2f;
    /*[SerializeField, Range(0f, 1f)][Header("明度（高いほど明るくなる）")]*/ private float pastelBrightness = 0.96f;

    private RectTransform rectTransform;
    private RectTransform parentRect;
    private Vector2 moveDirection; // 進む方向のベクトル

    // レインボー用の変数
    private Image targetImage;
    private float hueCount = 0f;

    // シーン内にいるすべての動くアイコンを保持する静的配列
    private static RainbowRotateImage[] allItems;

    // 外部からRectTransformを安全に取得できるようにするプロパティ
    public RectTransform MyRectTransform
    {
        get
        {
            if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
            return rectTransform;
        }
    }

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        targetImage = GetComponent<Image>();

        // 親の RectTransform を取得（画面端の判定用）
        if (rectTransform.parent != null)
        {
            parentRect = rectTransform.parent.GetComponent<RectTransform>();
        }

        // インスペクターで設定した `startColor` をHSVに変換する
        Color.RGBToHSV(startColor, out hueCount, out float S, out float V);

        // 初期の位置に色を即座に反映する
        // 彩度を 0.4 に下げてパステル調に、明度を 0.95 にして明るくする
        targetImage.color = Color.HSVToRGB(hueCount, pastelSaturation, pastelBrightness);

        // 初期移動方向をランダムな角度に設定
        float randomAngle = Random.Range(0f, 360f);
        moveDirection = new Vector2(Mathf.Cos(randomAngle * Mathf.Deg2Rad), Mathf.Sin(randomAngle * Mathf.Deg2Rad)).normalized;
    }

    void Update()
    {
        // 1. レインボー処理（色を変える）
        UpdateRainbowColor();

        // 2. 常に回転させる
        transform.Rotate(rotateSpeed * Time.deltaTime);

        // 3. 現在地を更新
        Vector2 currentPosition = MyRectTransform.anchoredPosition;
        currentPosition += moveDirection * moveSpeed * Time.deltaTime;

        // 4. 画面端での跳ね返り処理
        currentPosition = CheckScreenBounds(currentPosition);

        // 5. 他のオブジェクトとの衝突（跳ね返り）チェック
        CheckObjectCollisions(ref currentPosition);

        // 計算した新しい位置を反映する
        MyRectTransform.anchoredPosition = currentPosition;
    }

    /// <summary>
    /// レインボー（色相循環）処理
    /// </summary>
    private void UpdateRainbowColor()
    {
        if (targetImage == null) return;

        // 時間経過で色相（Hue）を増やす（インスペクターのスピードを反映）
        hueCount += Time.deltaTime * rainbowSpeed;

        // 1.0を超えたら0に戻す（ループ）
        if (hueCount > 1.0f)
        {
            hueCount -= 1.0f;
        }

        // HSVからRGBに変換してImageに反映
        targetImage.color = Color.HSVToRGB(hueCount, pastelSaturation, pastelBrightness);
    }

    /// <summary>
    /// 画面の端（親の範囲）での跳ね返り処理
    /// </summary>
    private Vector2 CheckScreenBounds(Vector2 pos)
    {
        if (parentRect == null) return pos;

        float parentWidth = parentRect.rect.width;
        float parentHeight = parentRect.rect.height;
        float myWidth = MyRectTransform.rect.width * MyRectTransform.localScale.x;
        float myHeight = MyRectTransform.rect.height * MyRectTransform.localScale.y;

        float minX = -parentWidth / 2f + myWidth / 2f;
        float maxX = parentWidth / 2f - myWidth / 2f;
        float minY = -parentHeight / 2f + myHeight / 2f;
        float maxY = parentHeight / 2f - myHeight / 2f;

        // 左右の端
        if (pos.x <= minX || pos.x >= maxX)
        {
            moveDirection.x *= -1f;
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
        }

        // 上下の端
        if (pos.y <= minY || pos.y >= maxY)
        {
            moveDirection.y *= -1f;
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
        }

        return pos;
    }

    /// <summary>
    /// 他のオブジェクト同士の衝突判定と反射処理
    /// </summary>
    private void CheckObjectCollisions(ref Vector2 currentPosition)
    {
        // シーン内の全アイテムを取得
        if (allItems == null)
        {
            allItems = FindObjectsByType<RainbowRotateImage>(FindObjectsSortMode.None);
        }

        foreach (var other in allItems)
        {
            // 自分自身とは判定しない
            if (other == null || other == this) continue;

            RectTransform otherRect = other.MyRectTransform;
            if (otherRect == null) continue;

            Vector2 otherPos = otherRect.anchoredPosition;

            // 2つのオブジェクト間の距離を計算
            float distance = Vector2.Distance(currentPosition, otherPos);

            // お互いの半径を合わせた距離よりも近ければ「衝突」とみなす
            float minDistance = this.collisionRadius + other.collisionRadius;

            if (distance < minDistance)
            {
                // ぶつかった方向のベクトルを計算
                Vector2 normal = (currentPosition - otherPos).normalized;

                // 進行方向を反射の法則で跳ね返らせる
                moveDirection = Vector2.Reflect(moveDirection, normal).normalized;

                // めり込み（重なり）を防ぐため、少しだけお互いを押し離す
                float overlap = minDistance - distance;
                currentPosition += normal * (overlap * 0.5f);

                break; // 1フレームに複数と同時にぶつかった場合のバグを防ぐため一旦抜ける
            }
        }
    }
}