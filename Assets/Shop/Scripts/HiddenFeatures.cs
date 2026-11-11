using System.Collections;
using UnityEngine;

public class HiddenFeatures : MonoBehaviour
{
    [SerializeField] private GameObject nanika;
    private bool isMeasuring = false; // 現在計測中かどうか
    private int clickCount = 0;        // 押された回数
    private float remainingTime = 5f; // 残り時間

    private int hiddenCount = 25; // インスペクターから変更できるようにすると便利

    /// <summary>
    /// 連打するボタンの OnClick から呼び出すメソッド
    /// </summary>
    public void OnClickd()
    {
        // まだ計測が始まっていないなら、5秒の計測をスタートする
        if (!isMeasuring)
        {
            StartCoroutine(MeasureRoutine());
            return; // 1回目を処理したのでここで抜ける
        }

        // 計測中の場合のみ、押された回数を増やす
        if (isMeasuring)
        {
            clickCount++;

            // 規定回数に達したら隠し機能を起動して計測をリセットする
            if (clickCount >= hiddenCount)
            {
                HiddenFeaturesActive();

                // 
                StopAllCoroutines();
                isMeasuring = false;
            }
        }
    }

    /// <summary>
    /// 5秒間計測を行うコルーチン
    /// </summary>
    private IEnumerator MeasureRoutine()
    {
        isMeasuring = true;
        clickCount = 1; // 最初に押された1回目をカウント
        remainingTime = 5f;

        // 5秒間ループする
        while (remainingTime > 0f)
        {
            remainingTime -= Time.deltaTime; // 経過時間を引いていく
            yield return null; // 1フレーム待つ
        }

        // 5秒経過（タイムアップ）
        remainingTime = 0f;
        isMeasuring = false;

    }

    /// <summary>
    /// 隠し機能のオンオフ
    /// </summary>
    private void HiddenFeaturesActive()
    {
        if (nanika != null)
        {
            // 現在の状態を反転させる
            nanika.SetActive(!nanika.activeSelf);
        }
    }
}