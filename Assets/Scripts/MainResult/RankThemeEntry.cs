using System;

// ランク1つ分の色設定(#RRGGBB 形式)
[Serializable]
public class RankThemeEntry
{
    public string rank;
    public string background = "#EEEEEE"; // 画面の背景色
    public string accent = "#999999";     // ランクの帯・文字などの強調色
}
