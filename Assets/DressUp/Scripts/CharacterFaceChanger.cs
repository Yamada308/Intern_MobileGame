using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.U2D.Aseprite;
using UnityEngine.TextCore.Text;
using Unity.VisualScripting;

public class CharacterFaceChanger : MonoBehaviour
{
    [Header("表示先")]
    [SerializeField] Image faceImage;

    [Header("切り替え設定")]
    [SerializeField] float interval = 3f;
    [SerializeField] bool randomOrder = true;

    [Header("表情の画像(CSV未使用の場合)")]
    [SerializeField] Sprite[] face;

    [Header("表情の画像(CSV使用の場合)")]
    [SerializeField] bool useCSV = false;
    [SerializeField] ItemCategory faceCategory;

    readonly List<Sprite> pool = new();
    int currentIndex = -1;
    Coroutine routine;

    void OnEnable()
    {
        BuildPool();
        
        if(faceImage == null || pool.Count == 0)
        {
            return;
        }

        Show(0);

        routine = StartCoroutine(Loop());
    }

    //表情の候補を集める
    void BuildPool()
    {
        pool.Clear();

        if(useCSV)
        {
            var db = ItemDatabaseCSV.Instance;

            if(db == null )
            {
                Debug.LogWarning("ItemDataCSVがないよ");
                return;
            }

            foreach(int id in db.GetItemsByCategory(faceCategory).OrderBy(x => x))
            {
                var sprite = ItemSpriteLoader.Load(db.GetItem(id));
                
                if(sprite != null)
                {
                    pool.Add(sprite);
                }
            }
        }
        else if(face != null)
        {
            pool.AddRange(face.Where(s => s != null));
        }
    }

    IEnumerator Loop()
    {
        while(true)
        {
            //0以下だと毎フレーム切り替わるので、下限を決めておく
            yield return new WaitForSeconds(Mathf.Max(0.1f, interval));
            Next();
        }
    }

    void Next()
    {
        if(pool.Count <= 1)
        {
            return;
        }

        int next;

        if(randomOrder)
        {
            //同じ表情が出ないように選び直す
            do
            {
                next = Random.Range(0, pool.Count);
            }
            while (next == currentIndex);
        }
        else
        {
            next = (currentIndex + 1) % pool.Count;
        }

        Show(next);
    }

    void Show(int index)
    {
        currentIndex = index;
        faceImage.sprite = pool[index];
        faceImage.enabled = true;
    }
}
