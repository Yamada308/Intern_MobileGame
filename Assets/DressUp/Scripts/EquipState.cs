using System;
using System.Collections.Generic;

/// <summary>
/// 装備状態
/// </summary>
public class EquipState
{
    //枠ごとに装備中のアイテムを入れておく
    readonly Dictionary<ItemCategory, ItemData> equipped = new();

    public event Action Changed;

    //着ているアイテムをまとめて返す
    public IEnumerable<ItemData> Items => equipped.Values;

    //指定した枠で着ているアイテムを返す。何も着ていなければnull
    public ItemData Get(ItemCategory slot) => equipped.TryGetValue(slot, out var item) ? item : null;

    //衣装を着る
    public void Equip(ItemData item)
    {
        //アイテムが無い or カテゴリが無いなら何もしない
        if (item == null || item.category == ItemCategory.NonCategory)
        {
            return;
        }

        //talkHead などは頭の枠、のように枠に直してから入れる
        equipped[CategoryUtil.ToSlot(item.category)] = item;

        Changed?.Invoke();
    }

    //衣装を脱ぐ(slotは枠のカテゴリ)
    public void Unequip(ItemCategory slot)
    {
        if (equipped.Remove(slot)) Changed?.Invoke();
    }
}