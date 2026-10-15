using System;
using UnityEngine;

// ランク1つ分の画像(Inspector で、ランクの文字と画像を組にして登録する)
[Serializable]
public class RankSpriteEntry
{
    public string rank;     // "S" "A" "B" "C"
    public Sprite sprite;   // そのランクの画像
}
