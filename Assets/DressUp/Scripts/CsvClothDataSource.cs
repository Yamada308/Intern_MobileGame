using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CsvClothDataSource : IClothDataSource
{
    // 着せ替えで扱うカテゴリ(この3つだけをリストに出す)
    static readonly ItemCategory[] DressUpCategories =
    {
        ItemCategory.Headpiece,
        ItemCategory.Clothes,
        ItemCategory.Pants,
        ItemCategory.ScreenCustomization,
    };

    // 所持している衣装の一覧を作って返す
    public IReadOnlyList<ItemData> GetOwnedItems()
    {
        var result = new List<ItemData>();

        var db = ItemDatabaseCSV.Instance;
        if (db == null)
        {
            Debug.LogError("ItemDatabaseCSV instance is null.");
            return result;
        }

        foreach (ItemCategory cat in DressUpCategories)
        {
            foreach (int id in db.GetItemsByCategory(cat).OrderBy(x => x))
            {
                var item = db.GetItem(id);
                if (item != null) result.Add(item);
            }
        }

        return result;
    }

    // ★前回着ていた衣装のidを、保存ファイルから読む
    public IReadOnlyList<int> GetEquippedIds()
    {
        var data = OutFitSaveStore.Load();
        return OutFitSaveStore.Current(data).items.Select(e => e.itemID).ToList();
    }

    // ★今着ている衣装のidを、保存ファイル(OutFitData.json)に書く
    public void SaveEquippedIds(IReadOnlyList<int> ids)
    {
        Debug.Log($"SaveEquippedIds が呼ばれました: {ids.Count}件");

        var db = ItemDatabaseCSV.Instance;

        var data = OutFitSaveStore.Load();
        var outfit = OutFitSaveStore.Current(data);

        outfit.items = new List<EquippedEntry>();
        foreach (int id in ids)
        {
            var item = db?.GetItem(id);
            if (item == null) continue;

            outfit.items.Add(new EquippedEntry
            {
                category = item.category.ToString(),
                itemID = id,
            });
        }

        OutFitSaveStore.Save(data);
    }
}