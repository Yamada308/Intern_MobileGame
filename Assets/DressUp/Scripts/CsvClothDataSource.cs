using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

public class CsvClothDataSource : IClothDataSource
{
    //所持している衣装の一覧を作って返す
    public IReadOnlyList<ItemData> GetOwnedItems()
    {
        var result = new List<ItemData>();

        // CSVから衣装データを読み込む
        var db = ItemDatabaseCSV.Instance;

        //ItemDatabaseCSVがなければnullを返す
        if(db == null)
        {
            Debug.LogError("ItemDatabaseCSV instance is null.");
            return result;
        }

        foreach (ItemCategory cat in Enum.GetValues(typeof(ItemCategory)))
        {
            //カテゴリ無しはリストに出さない
            if (cat == ItemCategory.NonCategory) continue;

            //そのカテゴリのアイテムidの一覧をもらい、idの小さい順に並べて1つずつ処理数る
            foreach(int id in db.GetItemsByCategory(cat).OrderBy(x => x))
            {
                //idからItemDataを取得
                var item = db.GetItem(id);

                //見つかった時だけリストに追加
                if(item != null)
                {
                    result.Add(item);
                }
            }
        }

        return result;
    }

    public IReadOnlyList<int> GetEquippedIds() => new List<int>();

    //仮実装
    public void SaveEquippedIds(IReadOnlyList<int> ids)
        => Debug.Log($"保存(仮):[{string.Join(", ",ids)}]");
}
