using UnityEngine;
using UnityEngine.UI;

public class CharacterFullScreen : MonoBehaviour
{
    [SerializeField] RectTransform characterArea;
    [SerializeField] GameObject[] hideOnFullScreen;
    [SerializeField] Button toggleButton;

    [SerializeField] Image buttonIcon;
    [SerializeField] Sprite enterSprite;
    [SerializeField] Sprite exitSprite;

    bool IsFullScreen;

    Vector2 savedAnchorMin, savedAnchorMax, savedOffsetMin, savedOffsetMax;
    int savedSiblingIndex;
    int savedButtonSiblingIndex;

    void Awake()
    {
        //ボタンを押されたらtoggleを呼ぶ。
        //インスペクターのonClickには設定しないこと
        toggleButton.onClick.AddListener(Toggle);    
    }

    public void Toggle()
    {
        Debug.Log("全画面ボタンが押されました");
        SetFullScreen(!IsFullScreen);
    }

    void SetFullScreen(bool on)
    {
        if (on == IsFullScreen) return;

        IsFullScreen = on;

        if(on)
        {
            //今の大きさ・位置・重なり順を保存
            savedAnchorMin = characterArea.anchorMin;
            savedAnchorMax = characterArea.anchorMax;
            savedOffsetMin = characterArea.offsetMin;
            savedOffsetMax = characterArea.offsetMax;
            savedSiblingIndex = characterArea.GetSiblingIndex();
            savedButtonSiblingIndex = toggleButton.transform.GetSiblingIndex();

            //広げる
            characterArea.anchorMin = Vector2.zero;
            characterArea.anchorMax = Vector2.one;
            characterArea.offsetMin = Vector2.zero;
            characterArea.offsetMax = Vector2.zero;

            //一番手前に出す   
            characterArea.SetAsLastSibling();

            //ボタンをキャラ領域より手前に出す
            if(toggleButton.transform.parent == characterArea.parent)
            {
                toggleButton.transform.SetAsLastSibling();
            }
        }
        else
        {
            //保存しておいた状態に戻す
            characterArea.anchorMin = savedAnchorMin;
            characterArea.anchorMax = savedAnchorMax;
            characterArea.offsetMin = savedOffsetMin;
            characterArea.offsetMax = savedOffsetMax;
            characterArea.SetSiblingIndex(savedSiblingIndex);

            if (toggleButton.transform.parent == characterArea.parent)
            {
                toggleButton.transform.SetSiblingIndex(savedButtonSiblingIndex);
            }
        }

        //他のUIを隠す
        foreach(var go in hideOnFullScreen)
        {
            if(go != null)
            {
                go.SetActive(!on);
            }
        }

        if(buttonIcon != null && enterSprite != null && exitSprite != null)
        {
            buttonIcon.sprite = on ?exitSprite : enterSprite;
        }
    }
}
