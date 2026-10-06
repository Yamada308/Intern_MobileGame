using UnityEngine;

public class PopupManager : MonoBehaviour
{
    [SerializeField][Header("表示/非表示させたいPopup")]
    private GameObject popupObject;

    void Start()
    {
        // 最初にポップアップを非表示にする
        if (popupObject != null)
        {
            popupObject.SetActive(false);    // ポップアップ表示
        }
    }

    // ポップアップを表示
    public void OpenPopup()
    {
        if (popupObject != null)
        {
            popupObject.SetActive(true);    // ポップアップ表示
        }
    }

    // ポップアップを非表示
    public void ClosePopup()
    {
        if (popupObject != null)
        {
            popupObject.SetActive(false);   // ポップアップ非表示
        }
    }
}