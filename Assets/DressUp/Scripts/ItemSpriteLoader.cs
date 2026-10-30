using System.IO;
using UnityEngine;

public class ItemSpriteLoader
{
    //itemの画像を読み込んで返す
    public static Sprite Load(ItemData item)
    {
        //itemが無い or 画像のパスが空ならnullを返す
        if (item == null || string.IsNullOrEmpty(item.AssetsPass))
        {
            return null;
        }

        //Resourcesフォルダの中から画像を探して読み込む
        var sprite = Resources.Load<Sprite>(item.AssetsPass);

        if (sprite == null)
        {
            Debug.LogWarning($"アイコンが見つかりません:{item.AssetsPass}");
        }

        return sprite;
    }

    //キャラに重ねる着用用の画像を読む
    public static Sprite LoadWear(ItemData item)
    {
        if (item == null || string.IsNullOrEmpty(item.AssetsPass)) return null;

        var sprite = Resources.Load<Sprite>(item.AssetsPass + "_wear");
        if (sprite != null) return sprite;

        Debug.LogWarning($"着用用の画像が見つかりません: {item.AssetsPass}_wear(アイコンで代用)");
        return Resources.Load<Sprite>(item.AssetsPass);   // 開発中だけの代用
    }

    //二枚目のレイヤー画像を読む
    public static Sprite LoadLayer(ItemData item)
    {
        // 服の枠(Clothes と talkCloth)だけ対応
        if (item == null || CategoryUtil.ToSlot(item.category) != ItemCategory.Clothes)
        {
            return null;
        }

        if (string.IsNullOrEmpty(item.clothesDownAssetsPass))
        {
            return null;
        }

        var sprite = Resources.Load<Sprite>(item.clothesDownAssetsPass);

        if (sprite == null)
        {
            Debug.LogWarning($"レイヤー画像が見つかりません:{item.clothesDownAssetsPass}");
        }
        return sprite;
    }

    //アイコン用の画像を読む
    public static Sprite LoadIcon(ItemData item)
    {
        if (item == null) return null;

        if (!string.IsNullOrEmpty(item.iconAssetsPass))
        {
            string path = Path.ChangeExtension(item.iconAssetsPass.Trim(), null);
            var sprite = Resources.Load<Sprite>(path);

            if (sprite != null) 
            {
                return sprite; 
            }

            Debug.LogWarning($"アイコン画像が見つかりません: {item.iconAssetsPass}(AssetsPassで代用)");
        }

        return Load(item);
    }
}