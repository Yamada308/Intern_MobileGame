using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

//キャラクター表示
public class CharacterView : MonoBehaviour
{
    [Header("デフォルト表示(指定カテゴリの画像を全部重ねる)")]
    [SerializeField] RectTransform defaultLayerRoot;   // キャラ全体にストレッチした空のオブジェクト
    [SerializeField] ItemCategory defaultCategory = ItemCategory.talk;
    [SerializeField] bool showOnlyWhenNothingEquipped = true;

    [Header("着せ替え")]
    [SerializeField] Image headpieceImage;
    [SerializeField] Image clothesImage;
    [SerializeField] Image pantsImage;
    [SerializeField] Image clothesLayerImage;

    bool defaultBuilt;
    static bool IsDefault(ItemData item) =>
        item != null && OutFitSaveStore.IsDefaultItem(item.id);

    public void Refresh(EquipState state)
    {
        var head = state.Get(ItemCategory.Headpiece);
        var clothes = state.Get(ItemCategory.Clothes);
        var pants = state.Get(ItemCategory.Pants);

        // 全部デフォルト(or 未装備)ならtalk画像を出す
        bool allDefault = (head == null || IsDefault(head))
                       && (clothes == null || IsDefault(clothes))
                       && (pants == null || IsDefault(pants));
        RefreshDefaultLayers(allDefault);

        // デフォルトアイテム自体の画像は貼らない
        var shownHead = IsDefault(head) ? null : head;
        var shownClothes = IsDefault(clothes) ? null : clothes;
        var shownPants = IsDefault(pants) ? null : pants;

        Apply(headpieceImage, shownHead);
        Apply(clothesImage, shownClothes);
        ApplyLayer(clothesLayerImage, shownClothes);
        Apply(pantsImage, shownPants);
    }

    void RefreshDefaultLayers(bool allDefault)
    {
        if (defaultLayerRoot == null) return;

        BuildDefaultLayers();
        defaultLayerRoot.gameObject.SetActive(!showOnlyWhenNothingEquipped || allDefault);
    }

    // 指定カテゴリの画像を、ID順に全部Imageとして作る(最初の1回だけ)
    void BuildDefaultLayers()
    {
        if (defaultBuilt) return;

        var db = ItemDatabaseCSV.Instance;
        if (db == null)
        {
            Debug.LogWarning("ItemDatabaseCSV がありません");
            return; // 次のRefreshでまた試す
        }

        defaultBuilt = true;

        // IDが小さいものが奥、大きいものが手前になる
        foreach (int id in db.GetItemsByCategory(defaultCategory).OrderBy(x => x))
        {
            var sprite = ItemSpriteLoader.Load(db.GetItem(id));
            if (sprite == null) continue;

            var go = new GameObject($"Default_{id}", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(defaultLayerRoot, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
        }
    }

void Apply(Image img, ItemData item)
    {
        // 何も着ていないカテゴリは非表示
        if (item == null)
        {
            img.enabled = false;
            return;
        }

        // 衣装の画像をセット
        img.sprite = ItemSpriteLoader.LoadWear(item);
        img.enabled = img.sprite != null;

       
    }

    void ApplyLayer(Image layerImg,ItemData item)
    {
        if (layerImg == null)
        {
            return; 
        }

        Sprite layerSprite = ItemSpriteLoader.LoadLayer(item);

        if (layerSprite == null)
        {
            // 服を着ていないor2枚目が無い服は非表示
            layerImg.enabled = false;
            return;
        }

        layerImg.sprite = layerSprite;
        layerImg.enabled = true;

        Place(layerImg, item);
    }

    //衣装ごとの合わせ位置を反映する
    void Place(Image img,ItemData item)
    {
        var fit = ClothFitStore.Get(item.id);
        var rt = img.rectTransform;

        // 位置のずれ
        rt.anchorMin = new Vector2(fit.offsetX, fit.offsetY);
        rt.anchorMax = new Vector2(1f + fit.offsetX, 1f + fit.offsetY);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // 大きさは倍率(画像の中心を基準に拡大縮小)
        rt.localScale = Vector3.one * fit.scale;
    }
}