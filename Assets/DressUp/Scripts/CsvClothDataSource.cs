using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class CsvClothDataSource : IClothDataSource
{
    // 着せ替えで扱うカテゴリ(デフォルト衣装用の3つも含める)
    static readonly ItemCategory[] DressUpCategories =
    {
        ItemCategory.Headpiece,
        ItemCategory.Clothes,
        ItemCategory.Pants,
        ItemCategory.ScreenCustomization,
        ItemCategory.talkHead,
        ItemCategory.talkPants,
        ItemCategory.talkCloth,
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

        var ids = new List<int>();

        // 所持データのJSONファイルを直接読む
        string path = GetAcquiredItemFilePath();
        if (File.Exists(path))
        {
            var saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
            if (saveData != null)
            {
                ids.AddRange(saveData.inventory.Where(x => x.count > 0).Select(x => x.itemID));
            }
        }

        // デフォルト衣装は、いつでも着られるようにする
        ids.AddRange(OutFitSaveStore.DefaultItemIDs);

        foreach (int id in ids.Distinct().OrderBy(x => x))
        {
            var item = db.GetItem(id);
            if (item == null)
            {
                Debug.LogWarning($"[所持] id {id} がCSVに見つかりません");
                continue;
            }

            // 着せ替え対象のカテゴリだけ残す
            if (!DressUpCategories.Contains(item.category))
            {
                Debug.LogWarning($"[所持] id {id} はカテゴリ {item.category} なので除外");
                continue;
            }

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
        return OutFitSaveStore.LoadEquippedIds();
    }

    // 今着ている衣装のidを、保存ファイル(OutFitData.json)に書く
    public void SaveEquippedIds(IReadOnlyList<int> ids)
    {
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