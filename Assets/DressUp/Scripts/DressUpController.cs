using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] GameObject ownedDim;
    [Header("デフォルトの配信画面")]
    [SerializeField] string defaultScreenName = "デフォルト";
    [SerializeField] Sprite defaultScreenIcon;
    [SerializeField] ScrollRect equippedScroll;

    //ボタン関連
    [SerializeField] GameObject[] tabNormalObjects;
    [SerializeField] GameObject[] tabSelectedObjects;

    [SerializeField] Sprite[] equippedFrames;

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

    //タップして脱げるカテゴリ
    static readonly ItemCategory[] RemovableCategory =
    {
        ItemCategory.Headpiece,
    };


    // そのカテゴリのデフォルト衣装(所持リストから探す)
    ItemData FindDefault(ItemCategory cat) =>
        owned.Find(x => x.category == cat && OutFitSaveStore.IsDefaultItem(x.id));

    bool IsEquipped(ItemData item)
    {
        var worn = state.Get(item.category);
        return worn != null && worn.id == item.id;
    }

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

        FillDefaults();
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

        //下のリストはキャラ着せ替えと同じ
        //配信画面の着せ替えの時だけ位画像をかぶせる
        if(ownedDim != null)
        {
            ownedDim.SetActive(isStreamMode);
        }

        UpdateTabVisual(tabIndex);
        Refresh();

        //右のリストを右上へ戻す(切り替えた時途中の位置から開始しないよう)
        if(equippedScroll != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(equippedScroll.content);
            equippedScroll.verticalNormalizedPosition = 1f;
        }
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
        // 左のプレビューを更新
        character.Refresh(state);
        if (steamScreen != null) steamScreen.Refresh(state);

        // 下のリストは両着せ替えでも、キャラの衣装を出す(配信画面モードでは暗い画像で使えない)
        var characterOwned = owned.Where(x => CharacterCategories.Contains(x.category)).ToList();
        ownedList.Show(characterOwned, item => state.Equip(item), isDimmed: IsEquipped);

        if (isStreamMode)
        {
            //デフォルト
            var defaultEntry = new ManualEntry
            {
                name = defaultScreenName,
                icon = defaultScreenIcon,
                onClick = () => state.Unequip(ItemCategory.ScreenCustomization)
            };

            Debug.Log("デフォルトの配信画面ボタンを出します");

            //三パターンを出力 
            var ownedInMode = owned.Where(x => currentCategories.Contains(x.category)).ToList();
            equippedList.Show(ownedInMode, item => state.Equip(item), head: defaultEntry);
        }
        else
        {
            // 着ている服を、頭・服・ズボンの固定位置で出す(着ていない場所は空欄)
            var slots = CharacterCategories.Select(cat => state.Get(cat)).ToList();

            equippedList.Show(slots, item =>
            {
                if (RemovableCategory.Contains(item.category) && !OutFitSaveStore.IsDefaultItem(item.id))
                {
                    var d = FindDefault(item.category);
                    if (d != null) state.Equip(d);          // デフォルトに戻す
                    else state.Unequip(item.category);
                }
            }, equippedFrames);

        }
    }

    void UpdateTabVisual(int selectedIndex)
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            bool selected = (i == selectedIndex);

            // 大きさ
            tabButtons[i].localScale = Vector3.one * (selected ? selectedScale : 1f);

            // 通常用・選択中用のオブジェクトを切り替える
            if (tabNormalObjects != null && i < tabNormalObjects.Length && tabNormalObjects[i] != null)
            {
                tabNormalObjects[i].SetActive(!selected);
            }

            if (tabSelectedObjects != null && i < tabSelectedObjects.Length && tabSelectedObjects[i] != null)
            {
                tabSelectedObjects[i].SetActive(selected);
            }
        }
    }

    // 頭・服・ズボンが空のところに、デフォルトを着せる
    void FillDefaults()
    {
        foreach (var cat in CharacterCategories)
        {
            if (state.Get(cat) != null) continue;

            var d = FindDefault(cat);
            if (d != null) state.Equip(d);
        }
    }

}
