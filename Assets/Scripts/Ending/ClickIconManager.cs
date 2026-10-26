using System.Collections;
using UnityEngine;

public class ClickIconManager : MonoBehaviour
{
    // ふよふよさせたい対象（ RectTransform）
    private RectTransform rectTransform;
    [SerializeField][Header("上下に移動するクリック待ちアイコン")] private GameObject clickIcon;

    [Header("ふよふよの設定")]
    [SerializeField][Header("揺れる幅（ピクセル）")] private float floatAmplitude = 20.0f; // どれくらい上下に動くか
    [SerializeField][Header("揺れるスピード")] private float floatSpeed = 2.0f;       // どれくらい速く動くか

    private Vector2 initialPosition; // 最初の位置を記憶する変数
    private Coroutine floatingCoroutine;

    IEnumerator Start()
    {
        // 傘の遷移を待つ
        while (SceneTransition.IsBusy)
        {
            yield return null;
        }

        // 一拍空ける
        yield return new WaitForSeconds(0.8f);

        // clickIconが指定されている場合はそのRectTransformを取得する
        if (clickIcon != null)
        {
            rectTransform = clickIcon.GetComponent<RectTransform>();
        }
        else
        {
            // 指定されていない場合は自分自身のRectTransformを取得する
            rectTransform = GetComponent<RectTransform>();
        }

        if (rectTransform != null)
        {
            // 最初の位置を覚えておく
            initialPosition = rectTransform.anchoredPosition;

            // ふよふよさせるコルーチンを開始
            StartFloating();
        }
    }

    /// <summary>
    /// ふよふよモーションを開始するメソッド
    /// </summary>
    public void StartFloating()
    {
        if (floatingCoroutine != null)
        {
            StopCoroutine(floatingCoroutine);
        }
        floatingCoroutine = StartCoroutine(ClickIconMotion());
    }

    /// <summary>
    /// ふよふよモーションを停止するメソッド
    /// </summary>
    public void StopFloating()
    {
        if (floatingCoroutine != null)
        {
            StopCoroutine(floatingCoroutine);
            floatingCoroutine = null;
        }
        // 止める時は元の位置に戻す
        rectTransform.anchoredPosition = initialPosition;

        if (floatingCoroutine != null)
        {
            StopCoroutine(floatingCoroutine);
            floatingCoroutine = null;
        }

        if (rectTransform != null)
        {
            // 止める時は元の位置に戻す
            rectTransform.anchoredPosition = initialPosition;
        }
    }

    /// <summary>
    /// 無限にふよふよさせるコルーチン
    /// </summary>
    private IEnumerator ClickIconMotion()
    {
        float timeCount = 0; // 時間をカウントする変数

        while (true) // 無限ループ（ゲームが動いている間はずっと）
        {
            timeCount += Time.deltaTime; // 毎フレームの経過時間を足していく

            // Mathf.Sinを使って上下の揺れを計算する
            float yOffset = Mathf.Sin(timeCount * floatSpeed) * floatAmplitude;

            // 最初の位置に計算した上下のズレを足して新しい座標にする
            rectTransform.anchoredPosition = new Vector2(initialPosition.x, initialPosition.y + yOffset);

            // 次のフレームまで待つ
            yield return null;
        }
    }
}
