using System;
using System.Collections.Generic;
using UnityEngine;

public class ClothListView : MonoBehaviour
{
    [SerializeField] RectTransform content;
    [SerializeField] ClothItemButton itemPrefab;

    //いちょど作ったボタンを溜めておくいれば
    readonly List<ClothItemButton> pool = new();

    //一覧を表示
    public void Show(IEnumerable<ItemData> items,Action<ItemData> onClick)
    {
        int i = 0;  //今何番目のマスを処理しているか

        //衣装を1つずつ取り出して、対応するマスに表示していく
        foreach(var item in items)
        {
            //プールのボタンが足りなければitemPrefabから新しく作る
            if(i >= pool.Count)
            {
                pool.Add(Instantiate(itemPrefab, content));
            }

            //ラムダ式の中で使うために変数にコピーしておく
            //↑ループが進んだ時別のアイテムを指してしまう事故が起きうる
            var captured = item;

            //マスを表示状態にして、衣装の情報と推されたときの処理を設定
            pool[i].gameObject.SetActive(true);
            pool[i].SetUp(captured, () => onClick(captured));

            i++;
        }

        //使わなかった残りのボタンは、削除せず非表示にする
        for(; i< pool.Count;i++)
        {
            pool[i].gameObject.SetActive(false);
        }
    }
}
