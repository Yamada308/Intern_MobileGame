using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClothItemButton : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameText;
    [SerializeField] Button button;

    //このマスに衣装の情報を設定する
    public void SetUp(ItemData item,Action onClick)
    {
        //名前を表示
        nameText.text = item.name;

        icon.type = Image.Type.Simple;
        icon.preserveAspect = true;

        //画像を読み込んで表示
        icon.sprite = ItemSpriteLoader.Load(item);

        //画像がないときはImageを非表示にする
        icon.enabled = icon.sprite != null;

        //ボタンの再利用対策
        button.onClick.RemoveAllListeners();

        //新しい推されたときの処理を登録する
        button.onClick.AddListener(() => onClick?.Invoke());
    }
    
}
