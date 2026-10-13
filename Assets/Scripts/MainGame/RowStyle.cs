using System;
using UnityEngine;

/// <summary>
/// チャット1行の「枠の見た目」1セット。画像と色の組み合わせ。
/// 例: troll 用に、とげとげの背景と赤いフレームを入れる。
/// 画像は、枠として伸び縮みさせたいので、Sprite Editor で9分割(Border)を設定した画像を使う。
/// </summary>
[Serializable]
public class RowStyle
{
    [Header("コメントの背景")]
    public Sprite backgroundSprite;                          // 空なら Prefab の画像のまま
    public Color backgroundColor = new Color(1f, 1f, 1f, 1f);

    [Header("フレームの模様(背景の上に重ねる)")]
    public Sprite frameSprite;                               // 空ならフレームは出さない
    public Color frameColor = Color.white;
}
