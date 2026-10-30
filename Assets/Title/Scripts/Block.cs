using UnityEngine;
using System.Collections;

public class Block : MonoBehaviour
{
    [SerializeField][Header("自分自身")] private GameObject myObject;

    [Header("待ち時間")]
    [SerializeField]
    [Tooltip("拡大が終わったあと、オブジェクトが有効になるまでの待ち時間（秒）")]
    private float waitDuration = 1.0f;

    [Header("拡大エフェクトのスクリプト")]
    [SerializeField] private EffectScaleCurve effectScaleCurve;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // myObject をアクティブにしてブロックする
        if (myObject != null)
        {
            myObject.SetActive(true);
        }

        // 拡大終了＆指定秒数の待機コルーチンを開始する
        StartCoroutine(WaitAndActivateRoutine());
    }

    IEnumerator WaitAndActivateRoutine()
    {
        // 拡大エフェクトが完了する（IsScaledUp が true になる）まで待つ
        if (effectScaleCurve != null)
        {
            yield return new WaitUntil(() => effectScaleCurve.IsScaledUp);
        }

        // 拡大が終わったあと、指定された秒数だけ待機する
        yield return new WaitForSeconds(waitDuration);

        // 指定時間が経過したら myObject を無効化してブロックを解除する
        if (myObject != null)
        {
            myObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}