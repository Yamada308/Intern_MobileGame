using System;
using System.Collections.Generic;
using System.Security.Principal;
using UnityEngine;

public class ClothListView : MonoBehaviour
{
    [SerializeField] RectTransform content;
    [SerializeField] ClothItemButton itemPrefab;

    //いちょど作ったボタンを溜めておくいれば
    readonly List<ClothItemButton> pool = new();

    //一覧を表示
    public void Show(IEnumerable<ItemData> items,Action<ItemData> onClick, Sprite[]frames = null,Func<ItemData,bool>isDimmed = null)
    {
        int i = 0;  //今何番目のマスを処理しているか

        //衣装を1つずつ取り出して、対応するマスに表示していく
        foreach (var item in items)
        {
            // プールのボタンが足りなければitemPrefabから新しく作る
            if (i >= pool.Count)
            {
                pool.Add(Instantiate(itemPrefab, content));
            }

            // マスは表示状態のままにする(非表示にすると詰まってしまうため)
            pool[i].gameObject.SetActive(true);

            //i番目のマスに使う枠
            Sprite frameSprite = (frames != null && i < frames.Length) ? frames[i] : null;
            pool[i].SetFrame(frameSprite);

            if (item == null)
            {
                // 着ていない場所は空欄にする
                pool[i].SetEmpty();
                pool[i].SetDim(false);
            }
            else
            {
                // ラムダ式の中で使うために変数にコピーしておく
                var captured = item;
                pool[i].SetUp(captured, () => onClick(captured));

                //暗く
                pool[i].SetDim(isDimmed != null && isDimmed(captured));
            }
            i++;
        }

        //使わなかった残りのボタンは、削除せず非表示にする
        for (; i< pool.Count;i++)
        {
            pool[i].gameObject.SetActive(false);
        }
    }
}
