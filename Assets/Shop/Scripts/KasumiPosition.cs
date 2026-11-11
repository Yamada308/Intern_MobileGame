using System.Collections;
using UnityEngine;

public class KasumiPosition : MonoBehaviour
{
    [SerializeField][Header("カスミスクロール")] private KasumiScroll kasumiScroll;

    private float spaceWidth = 0;

    IEnumerator Start()
    {
        // KasumiScroll 側で幅が取得できるまで待つ
        while (kasumiScroll == null || kasumiScroll.LoopWidth == 0)
        {
            yield return null;
        }

        spaceWidth = kasumiScroll.LoopWidth;

        // 分身を生成する処理を実行
        SpawnClones();
    }

    void SpawnClones()
    {
        Transform parentTransform = transform.parent;

        // 右側に分身を1つ目
        GameObject rightClone1 = Instantiate(gameObject, parentTransform);
        RemoveScriptFromClone(rightClone1); // 分身からスクリプトを消す
        Vector3 rightPos1 = transform.localPosition;
        rightPos1.x += spaceWidth;
        rightClone1.transform.localPosition = rightPos1;

        // 右側に2つ目
        GameObject rightClone2 = Instantiate(gameObject, parentTransform);
        RemoveScriptFromClone(rightClone2); // 分身からスクリプトを消す
        Vector3 rightPos2 = transform.localPosition;
        rightPos2.x += spaceWidth * 2f;
        rightClone2.transform.localPosition = rightPos2;

        // 左側に分身を生成
        GameObject leftClone = Instantiate(gameObject, parentTransform);
        RemoveScriptFromClone(leftClone); // 分身からスクリプトを消す
        Vector3 leftPos = transform.localPosition;
        leftPos.x -= spaceWidth;
        leftClone.transform.localPosition = leftPos;
    }

    // 生成された分身から KasumiPosition スクリプトを削除する専用の関数
    void RemoveScriptFromClone(GameObject clone)
    {
        KasumiPosition cloneScript = clone.GetComponent<KasumiPosition>();
        if (cloneScript != null)
        {
            Destroy(cloneScript);
        }
    }
}