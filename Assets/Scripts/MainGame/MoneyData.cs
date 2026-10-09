using System;

/// <summary>所持金のデータ(money.json の中身)</summary>
[Serializable]
public class MoneyData
{
    public int version = 1;   // データの形式の番号(将来、形を変えたときの見分け用)
    public int money;         // 所持金(コイン)
}
