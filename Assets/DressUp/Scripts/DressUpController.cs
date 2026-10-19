using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DressUpController : MonoBehaviour
{
    //キャラ着せ替え
    [SerializeField] CharacterView character;
    [SerializeField] ClothListView ownedList;
    [SerializeField] ClothListView equippedList;
    [SerializeField] RectTransform[] tabButtons;
    [SerializeField] float selectedScale = 1.2f;

    //配信画面着せ替え
    [SerializeField] SteamScreenView steamScreen;
    [SerializeField] GameObject characterPanel;
    [SerializeField] GameObject steamPanel;
    [SerializeField] GameObject ownedPanel;

    //モードごとに、リストへ出すカテゴリ
    static readonly ItemCategory[] CharacterCategories =
    {
        ItemCategory.Headpiece,
        ItemCategory.Clothes,
        ItemCategory.Pants
    };

    static readonly ItemCategory[] StreamCategories =
    {
        ItemCategory.ScreenCustomization
    };

    bool isStreamMode;

    ItemCategory[] currentCategories = CharacterCategories;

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

        //最初はキャラ着せ替え
        ApplyMode(0);
    }

    //このオブジェクトが破棄されるときに呼ばれる
    void OnDestroy() => state.Changed -= OnChanged;

    //左のタブボタンが押されたときに呼ばれる
    public void OnTabSelected(int tabIndex) => ApplyMode(tabIndex);

    //モードを切り替えて、画面を更新する
    void ApplyMode(int tabIndex)
    {
       isStreamMode = tabIndex == 1;

        currentCategories = isStreamMode? StreamCategories : CharacterCategories;

        //左のプレビューを切り替える
        if(characterPanel != null)
        {
            characterPanel.SetActive(!isStreamMode);
        }

        if(steamPanel != null)
        {
            steamPanel.SetActive(isStreamMode);
        }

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
        Debug.Log($"[Refresh]　steamScreen={(steamScreen == null ? "null" : "OK")}");

        //左のキャラの見た目を更新
        character.Refresh(state);
        if (steamScreen != null) steamScreen.Refresh(state);

        //今のモードのカテゴリだけを、リストに出す
        var ownedInMode = owned.Where(x => currentCategories.Contains(x.category)).ToList();

        if(isStreamMode)
        {
            //配信画面着せ替え：右に3パターンの着せ替えを並べる
            equippedList.Show(ownedInMode, item => state.Equip(item));

            //下のリストは空に
            ownedList.Show(new List<ItemData>(), _ => { });
        }
        else
        {
            //キャラ着せ替え：　下→所持している衣装　右→今着用している衣装
            var equippedInMode = state.Items.Where(x => currentCategories.Contains(x.category)).ToList();

            ownedList.Show(ownedInMode, item => state.Equip(item));
            equippedList.Show(equippedInMode, item => state.Unequip(item.category));
        }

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
