using UnityEngine;
using UnityEngine.UI; 

//キャラクター表示
public class CharacterView : MonoBehaviour
{
    [SerializeField] Image headpieceImage;
    [SerializeField] Image clothesImage;
    [SerializeField] Image pantsImage;

    [SerializeField] Image clothesLayerImage;

    public void Refresh(EquipState state)
    {
        Apply(headpieceImage, state.Get(ItemCategory.Headpiece));

        var clothes = state.Get(ItemCategory.Clothes);
        Apply(clothesImage, clothes);
        ApplyLayer(clothesLayerImage, clothes);

        Apply(pantsImage, state.Get(ItemCategory.Pants));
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
        // 衣装ごとの合わせ位置を反映する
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