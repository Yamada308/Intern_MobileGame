using System;
using UnityEngine;

/// <summary>カウントダウンの1つぶんの画像(「3」「2」「1」「START!」などの文字ごと1枚にした画像)</summary>
[Serializable]
public class CountdownSpriteEntry
{
    public string key = "3";    // 出す文字(GameCountdown が渡す文字と同じにする。例: 3, 2, 1, START!)
    public Sprite sprite;
    public float scale = 1f;    // この画像だけの大きさの倍率(1 = ふつう、1.5 = 1.5倍。START! だけ大きくしたいときに使う)
}
