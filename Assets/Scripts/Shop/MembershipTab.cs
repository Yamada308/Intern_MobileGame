using UnityEngine;

public class MembershipTab : MonoBehaviour
{
    [SerializeField][Header("表示/非表示させたいアイテムとページカウント")]private GameObject itemObject;
    [SerializeField][Header("表示/非表示させたいメンバーシップ")] private GameObject membershipObject;

    /// <summary>
    /// タブが現在どちらを映してるか
    /// trueならアイテム、falseならメンバーシップ
    /// </summary>
    private bool isLook = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 最初にアイテム欄を表示する
        if (itemObject != null)
        {
            itemObject.SetActive(true);
        }
        // 最初にメンバーシップを非表示にする
        if (membershipObject != null)
        {
            membershipObject.SetActive(false);
        }
        
    }

    /// <summary>
    /// 表示の切り替え
    /// trueならアイテム、falseならメンバーシップ
    /// </summary>
    public void ChangeMembershipTab(bool change)
    {
        // アイテム欄が表示されてるなら
        if (!change && isLook)
        {
            itemObject.SetActive(false);    // アイテム欄を非表示に

            membershipObject.SetActive(true);   // メンバーシップを表示する

            isLook = false;
        }

        // メンバーシップが表示されてるなら
        else
        {
            itemObject.SetActive(true);    // アイテム欄を表示に

            membershipObject.SetActive(false);   // メンバーシップを非表示する

            isLook = true;

        }

    }


}
