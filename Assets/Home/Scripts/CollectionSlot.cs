using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class CollectionSlot : MonoBehaviour
{
    [Tooltip("アイテムの画像")]
    [SerializeField] private Image icon;

    [Tooltip("アイテム名")]
    [SerializeField] private TMP_Text nameText;

    [Tooltip("所持個数(x13 のように表示)")]
    [SerializeField] private TMP_Text countText;

    //CSVのデータと所持個数を受け取って、表示内容を設定
    public void Setup(ItemData data, int count)
    {
       if(nameText != null )
       {
           nameText.text = data.name;
       }

       if(countText != null)
       {
           countText.text = $"x{count}";
       }

        string raw = string.IsNullOrEmpty(data.iconAssetsPass) ? data.AssetsPass : data.iconAssetsPass;

        //CSVのassetsPassをResourcesからの相対パスとして読む。
        // Resources.Loadは拡張子を付けると見つからないので外す
        string path = Path.ChangeExtension(data.AssetsPass, null);
        Sprite sprite = Resources.Load<Sprite>(path);

        if (sprite != null)
        {
            icon.sprite = sprite;
        }
        else
        {
            Debug.LogWarning($"[CollectionSlot] 画像が見つかりません: {data.AssetsPass}");
        }
    }
}