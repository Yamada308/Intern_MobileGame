using System;
using UnityEngine;

public class SteamScreenView : MonoBehaviour
{
    //1パターン分の対応
    [Serializable]
    public class Pattern
    {
        public int itemID;      //ItemList.csvのid(ScreenCustomization)
        public GameObject root; //そのパターンのデザイン
    }

    [SerializeField] Pattern[] patterns;
    [SerializeField] int defaultPattenIndex = 0;    //何も選ばれていないとき出すパターン

    public void Refresh(EquipState state)
    {
        

        if (patterns == null || patterns.Length == 0)
        {
            return;
        }

        //今選ばれている配信画面アイテム
        var item = state.Get(ItemCategory.ScreenCustomization);

        //表示するパターンの番号を決める
        int index = Mathf.Clamp(defaultPattenIndex, 0, patterns.Length - 1);

        if(item != null)
        {
            int found = Array.FindIndex(patterns, p => p.itemID == item.id);

            if (found >= 0)
            {
                index = found;
            }
            else
            {
                Debug.LogWarning($"配信画面パターンにid{item.id}が登録されていません");
            }
        }
        Debug.Log($"[配信画面]選択id = {(item == null ? "無し" : item.id.ToString())}/表示パターン={index}");

        //選ばれたいとつだけ表示
        for(int i = 0;i < patterns.Length;i++)
        {
            if (patterns[i].root != null)
            {
                patterns[i].root.SetActive(i == index);
            }
        }
    }
}
