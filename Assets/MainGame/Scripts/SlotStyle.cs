using System;
using UnityEngine;

/// <summary>
/// 画面のパーツ1つ分の見た目(どのスロットに、どの画像・色を使うか)。
/// 画像が空、または色の「Override Color」が OFF の項目は、シーンに置いてある見た目のまま。
/// </summary>
[Serializable]
public class SlotStyle
{
    public ThemeSlot slot;
    public Sprite sprite;                       // 空ならそのまま
    public bool overrideColor;                  // ON のときだけ、下の色に変える
    public Color color = Color.white;
}
