using System.Collections.Generic;
public interface IClothDataSource
{
    //所持している衣装の一覧を返す
    IReadOnlyList<ItemData> GetOwnedItems();

    //キャラが規定対象のid一覧を返す
    //データ保存がない場合、空のリストを返す
    IReadOnlyList<int> GetEquippedIds();

    //今キャラが来ている衣装のidリストを保存する
    void SaveEquippedIds(IReadOnlyList<int> ids);
}
