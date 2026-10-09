using NUnit.Framework.Internal.Commands;
using UnityEngine;
using UnityEngine.UI;

public class CharacterView : MonoBehaviour
{
    [SerializeField] Image headPieceImage;
    [SerializeField] Image clothesImage;
    [SerializeField] Image pantsImage;

    //装備状態に合わせて、キャラの見た目を更新
    public void Refresh(EquipState state)
    {
        //カテゴリごとに装備しているものを調べ、対応するimageに反映
        Apply(headPieceImage, state.Get(ItemCategory.Headpiece));
        Apply(clothesImage, state.Get(ItemCategory.Clothes));
        Apply(pantsImage, state.Get(ItemCategory.Pants));
    }

    //1つのimageに衣装を反映
    void Apply(Image img,ItemData item)
    {
        //なにも装備していないカテゴリは、Imageを非表示にして終わり
        if(item == null)
        {
            img.enabled = false;
            return;
        }

        img.type = Image.Type.Simple;
        img.preserveAspect = true;

        //衣装の画像を読み込んでセット
        img.sprite = ItemSpriteLoader.Load(item);

        //画像が読み込めた時だけ表示する
        img.enabled = img.sprite != null;
    }
}
