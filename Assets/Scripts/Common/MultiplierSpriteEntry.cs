using System;
using UnityEngine;

/// <summary>倍率ひとつぶんの画像(「×1.5倍」などの文字ごと1枚にした画像)</summary>
[Serializable]
public class MultiplierSpriteEntry
{
    public float multiplier = 1f;   // この倍率のときに出す(1, 1.5, 2, 3, 4 など)
    public Sprite sprite;
}
