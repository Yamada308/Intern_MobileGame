using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClothItemButton : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameText;
    [SerializeField] Button button;
    [SerializeField] Image frame;
    [SerializeField] GameObject dim;

    CanvasGroup group;
    Sprite defaultFrame;
    bool frameCached;

    CanvasGroup Group
    {
        get
        {
            if(group == null)
            {
                group = gameObject.AddComponent<CanvasGroup>();            
            }
            return group;
        }
    }

    //このマスに衣装の情報を設定する
    public void SetUp(ItemData item,Action onClick)
    {
        //空欄から再利用された場合に備えて表示をもとに戻す
        Group.alpha = 1f;
        Group.interactable = true;
        Group.blocksRaycasts = true;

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

    public void SetEmpty()
    {
        button.onClick.RemoveAllListeners();

        Group.alpha = 0f;
        Group.interactable = false;
        Group.blocksRaycasts = false;
    }

    // 枠の画像を差し替える(nullならプレハブ本来の枠に戻す)
    public void SetFrame(Sprite sprite)
    {
        if (frame == null) return;

        // 最初に、本来の枠を覚えておく
        if (!frameCached)
        {
            defaultFrame = frame.sprite;
            frameCached = true;
        }

        frame.sprite = sprite != null ? sprite : defaultFrame;
    }

    public void SetDim(bool on)
    {
        if(dim != null)
        {
            dim.SetActive(on);
        }
    }
}
