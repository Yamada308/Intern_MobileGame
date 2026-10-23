using UnityEngine;

public class ItemSpriteLoader
{
    //itemの画像を読み込んで返す
    public static Sprite Load(ItemData item)
    {
        //itemがないor 画像のパスが空ならnullを返す
        if(item == null || string.IsNullOrEmpty(item.iconAssetsPass))
        {
            return null;
        }

        //Resourcesフォルダの中から画像を探して読み込む
        var sprite = Resources.Load<Sprite>(item.iconAssetsPass);

        if(sprite == null)
        {
            Debug.LogWarning($"アイコンが見つかりません:{item.iconAssetsPass}");
        }

        return sprite;
    }

    //キャラに重ねる着る用の画像を読む
    public static Sprite LoadWear(ItemData item)
    {
        if (item == null || string.IsNullOrEmpty(item.iconAssetsPass)) return null;

        var sprite = Resources.Load<Sprite>(item.iconAssetsPass + "_wear");
        if (sprite != null) return sprite;

        Debug.LogWarning($"着る用の画像が見つかりません: {item.iconAssetsPass}_wear(アイコンで代用)");
        return Resources.Load<Sprite>(item.iconAssetsPass);   // 開発中だけの代用
    }

    //二枚目のレイヤー画像を読む
    public static Sprite LoadLayer(ItemData item)
    {
        if(item == null || string.IsNullOrEmpty(item.clothesDownAssetsPass))
        {
            return null;
        }

        var sprite = Resources.Load<Sprite>(item.clothesDownAssetsPass);

        if(sprite != null)
        {
            Debug.LogWarning($"レイヤー画像が見つかりません:{item.clothesDownAssetsPass}");
        }
        return sprite;
    }
}
