using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class CsvClothDataSource : IClothDataSource
{
    // 着せ替えで扱うカテゴリ(この4つだけをリストに出す)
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

        // 所持データのJSONファイルを直接読む
        string path = GetAcquiredItemFilePath();
        if (!File.Exists(path))
        {
            Debug.Log($"所持データのファイルがありません: {path}");
            return result;
        }

        var saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        if (saveData == null) return result;

        // 所持データのid一覧を、idの昇順で回す(個数0以下は除外)
        var ownedIds = saveData.inventory
            .Where(x => x.count > 0)
            .Select(x => x.itemID)
            .Distinct()
            .OrderBy(x => x);

        foreach (int id in ownedIds)
        {
            var item = db.GetItem(id);
            if (item == null) continue;

            // 着せ替え対象のカテゴリだけ残す
            if (!DressUpCategories.Contains(item.category)) continue;

            result.Add(item);
        }

        return result;
    }

    // 所持データJSONの場所(ItemDataSaveManagerと同じパスにそろえる)
    static string GetAcquiredItemFilePath()
    {
#if UNITY_EDITOR
        return Path.Combine(Application.dataPath, "Resources/Data/Debug/AcquiredItemeData.json");
#else
        return Path.Combine(Application.persistentDataPath, "SaveData/AcquiredItemeData.json");
#endif
    }

    // 前回着ていた衣装のidを、保存ファイルから読む
    public IReadOnlyList<int> GetEquippedIds()
    {
        var data = OutFitSaveStore.Load();
        return OutFitSaveStore.Current(data).items.Select(e => e.itemID).ToList();
    }

    // 今着ている衣装のidを、保存ファイル(OutFitData.json)に書く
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