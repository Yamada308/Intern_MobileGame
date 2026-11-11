using System;
using System.Collections.Generic;

using UnityEngine;

public class ManualEntry
{
    public string name;
    public Sprite icon;
    public Action onClick;
}

public class ClothListView : MonoBehaviour
{
    [SerializeField] RectTransform content;
    [SerializeField] ClothItemButton itemPrefab;
    [SerializeField] bool animateFrame = false;

    //いちょど作ったボタンを溜めておくいれば
    readonly List<ClothItemButton> pool = new();

    ClothItemButton GetButton(int i)
    {
        if(i >= pool.Count)
        {
            pool.Add(Instantiate(itemPrefab, content));
        }

        //マスは表示状態のままにする
        pool[i].gameObject.SetActive(true);
        return pool[i]; 
    }

    //一覧を表示
    public void Show(IEnumerable<ItemData> items,
                     Action<ItemData> onClick,
                     Sprite[] frames = null,
                     Func<ItemData, bool> isDimmed = null,
                     ManualEntry head = null)
    {
        int i = 0;  //今何番目のマスを処理しているか

        if(head != null)
        {
            var headButton = GetButton(i);
            headButton.SetFrame(null);
            headButton.SetFrameShine(animateFrame);
            headButton.SetUpManual(head.name, head.icon, head.onClick);
            headButton.SetDim(false);
            i++;
        }

        //衣装を1つずつ取り出して、対応するマスに表示していく
        foreach (var item in items)
        {
            var button = GetButton(i);

            // i番目のマスに使う枠(指定がなければnull = 本来の枠)
            Sprite frameSprite = (frames != null && i < frames.Length) ? frames[i] : null;
            button.SetFrame(frameSprite);

            // 枠に光が走る演出(このリストでオンのときだけ)
            button.SetFrameShine(animateFrame && item != null);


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
