using UnityEngine;

public class ItemSpriteLoader
{
    //itemの画像を読み込んで返す
    public static Sprite Load(ItemData item)
    {
        //itemがないor 画像のパスが空ならnullを返す
        if(item == null || string.IsNullOrEmpty(item.assetsPass))
        {
            return null;
        }

        //Resourcesフォルダの中から画像を探して読み込む
        var sprite = Resources.Load<Sprite>(item.assetsPass);

        if(sprite == null)
        {
            Debug.LogWarning($"アイコンが見つかりません:{item.assetsPass}");
        }

        return sprite;
    }

    //キャラに重ねる着る用の画像を読む
    public static Sprite LoadWear(ItemData item)
    {
        if (item == null || string.IsNullOrEmpty(item.assetsPass)) return null;

        var sprite = Resources.Load<Sprite>(item.assetsPass + "_wear");
        if (sprite != null) return sprite;

        Debug.LogWarning($"着る用の画像が見つかりません: {item.assetsPass}_wear(アイコンで代用)");
        return Resources.Load<Sprite>(item.assetsPass);   // 開発中だけの代用
    }

    //二枚目のレイヤー画像を読む
    public static Sprite LoadLayer(ItemData item)
    {
        if(item == null || string.IsNullOrEmpty(item.clothesDownassetsPass))
        {
            return null;
        }

        var sprite = Resources.Load<Sprite>(item.clothesDownassetsPass);

        if(sprite != null)
        {
            Debug.LogWarning($"レイヤー画像が見つかりません:{item.clothesDownassetsPass}");
        }
        return sprite;
    }
}
