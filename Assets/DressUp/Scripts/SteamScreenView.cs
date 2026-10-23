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
    [SerializeField] GameObject defaultPattern;
    [SerializeField] int defaultPattenIndex = 0;    //何も選ばれていないとき出すパターン

    public void Refresh(EquipState state)
    {
        //選ばれている配信画面アイテム
        var item = state.Get(ItemCategory.ScreenCustomization);

        //表示するパターン番号
        int index = -1;

        if(item != null && patterns != null)
        {
            index = Array.FindIndex(patterns, p => p.itemID == item.id);

            if(index < 0)
            {
                Debug.LogWarning($"配信画面パターンid{item.id}が未登録");
            }
        }

        //標準が用意されていないときはpatternの中から出す
        if(index < 0 && defaultPattern == null && patterns.Length > 0)
        {
            index = Mathf.Clamp(defaultPattenIndex, 0, patterns.Length - 1);
        }

        //デフォルトを出すのはパターンが呼ばれていないとき
        if(defaultPattern != null)
        {
            defaultPattern.SetActive(index < 0);
        }

        //選ばれたものだけ表示
        if(patterns == null)
        {
            return;
        }

        for(int i = 0; i < patterns.Length; i++)
        {
            if (patterns[i].root != null)
            {
                patterns[i].root.SetActive(i == index);
            }
        }
    }
}
