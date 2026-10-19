using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DressUpController : MonoBehaviour
{
    [SerializeField] CharacterView character;
    [SerializeField] ClothListView ownedList;
    [SerializeField] ClothListView equippedList;
    [SerializeField] RectTransform[] tabButtons;
    [SerializeField] float selectedScale = 1.2f;

    [SerializeField] SteamScreenView steamScreen;
    [SerializeField] GameObject characterPanel;
    [SerializeField] GameObject steamPanel;


    IClothDataSource source;
    List<ItemData> owned;
    readonly EquipState state = new();

    void Start()
    {
        //データの窓口
        source = new CsvClothDataSource();
        
        //所持している衣装を取得し、リストにして持っておく
        owned = source.GetOwnedItems().ToList();

        //前回の装備を復元
        foreach (var id in source.GetEquippedIds())
        {
            var item = owned.Find(x => x.id == id);

            if (item != null)
            {
                state.Equip(item);
            }
        }

        state.Changed += OnChanged;

        UpdateTabVisual(0);

        //最初の画面の表示
        Refresh();
    }

    //このオブジェクトが破棄されるときに呼ばれる
    void OnDestroy() => state.Changed -= OnChanged;

    //左のタブボタンが押されたときに呼ばれる
    public void OnTabSelected(int tabIndex)
    {
        Debug.Log($"タブ{tabIndex}が押されました。");
        UpdateTabVisual(tabIndex);
        Refresh();
    }

    void OnChanged()
    {
        //今着ている衣装のidだけを取り出し、リストにして保存
        source.SaveEquippedIds(state.Items.Select(x => x.id).ToList());

        //画面の表示を更新
        Refresh();
    }

    void Refresh()
    {
        if (character == null) Debug.LogError("character が空です");
        if (ownedList == null) Debug.LogError("ownedList が空です");
        if (equippedList == null) Debug.LogError("equippedList が空です");

        //左のキャラの見た目を更新
        character.Refresh(state);

        //下の所持している衣装のリストを更新
        //タップされたら身に着ける
        ownedList.Show(owned, item => state.Equip(item));

        //右にキャラが今身に着けている衣装を並べるタップで脱ぐ
        equippedList.Show(state.Items.ToList(), item => state.Unequip(item.category));
    }

    void UpdateTabVisual(int selectedIndex)
    {
        for(int i = 0; i < tabButtons.Length; i++)
        {
            float scale = (i == selectedIndex) ? selectedScale : 1f;
            tabButtons[i].localScale = Vector3.one * scale;
        }
    }
}
