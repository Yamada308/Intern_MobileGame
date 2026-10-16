using System;
using System.Collections.Generic;

/// <summary>
/// 装備状態
/// </summary>
public class EquipState
{
    //装備中のアイテムを入れておく
    readonly Dictionary<ItemCategory, ItemData> equipped = new();

    public event Action Changed;

    //今着ているアイテムをまとめて返す
    public IEnumerable<ItemData> Items => equipped.Values;

    //指定カテゴリで今着ているアイテムを返す、なにも来ていなければnull
    public ItemData Get(ItemCategory category) => equipped.TryGetValue(category, out var item) ? item:null;

    //衣装を着る
    public void Equip(ItemData item)
    {
        //アイテムがナイ or カテゴリ無しなら何もしない
        if(item == null || item.category == ItemCategory.NonCategory)
        {
            return;
        }

        //同じカテゴリに既にあれば上書き無ければ追加
        equipped[item.category] = item;

        Changed?.Invoke();
    }

    //衣装を脱ぐ
    public void Unequip(ItemCategory category)
    {
        //Removeは消せたらtrue元からなければfalseを返す
        if(equipped.Remove(category)) Changed?.Invoke();
    }    
    
}
