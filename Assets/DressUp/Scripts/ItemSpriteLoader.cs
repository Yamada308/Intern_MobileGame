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
        return Resources.Load<Sprite>(item.assetsPass);
    }
}
