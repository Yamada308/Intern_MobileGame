using System;
using UnityEngine;

/// <summary>
/// チャット1行の「見た目」1セット。画像と色の組み合わせ。
/// 空(None)や OFF の項目は、行の Prefab の見た目のままになる。
/// 画像は、枠として伸び縮みさせたいので、Sprite Editor で9分割(Border)を設定した画像を使う。
/// </summary>
[Serializable]
public class RowStyle
{
    [Header("コメントの背景")]
    public Sprite backgroundSprite;                          // 空なら Prefab の画像のまま
    public bool overrideBackgroundColor;                     // ON のときだけ、下の色に変える(スパチャは金額の色を使うので OFF)
    public Color backgroundColor = Color.white;

    [Header("文字の色(名前と本文)")]
    public bool overrideTextColors;                          // ON のときだけ、下の色に変える(スパチャは金額の色を使うので OFF)
    public Color headerColor = Color.white;                  // 名前の色
    public Color textColor = Color.white;                    // 本文の色
    public bool boldText;                                    // ON にすると、名前と本文を太字にする(OFF なら Prefab のまま)

    [Header("スワイプしたときの色(行を左右に動かすと、背景がこの色に染まる)")]
    public bool overrideSwipeColors;                         // ON のときだけ、下の色に変える(OFF なら Prefab の色のまま)
    public Color swipeLeftColor = new Color(0.9f, 0.2f, 0.2f, 0.6f);    // 左(NG)に動かしたとき
    public Color swipeRightColor = new Color(0.2f, 0.8f, 0.4f, 0.6f);   // 右(OK)に動かしたとき

    [Header("コメント1つぶんの高さ")]
    public float minHeight = 0f;                             // コメント1つの最低の高さ。0 なら Prefab のまま(広げたいときは Prefab の値より大きくする)

    [Header("アイコン")]
    public bool showAvatar = true;                           // OFF にすると、デフォルトのアイコンを出さない
    public bool keepAvatarSpace = true;                      // アイコンを出さないとき、アイコンの場所をあけておく(OFF にすると、文字が左に詰まる)
    public Sprite avatarSprite;                              // アイコンの形(丸・四角など)。空なら Prefab のまま。人ごとの色はそのまま残る

    [Header("フレームの模様(背景の上に重ねる)")]
    public Sprite[] frameSprites;                            // 複数登録すると、行ごとにランダムで1つ選ぶ。1つなら固定、空ならフレームなし
    public Color frameColor = Color.white;

    /// フレームの画像を、登録の中からランダムに1つ選ぶ(なければ null)
    public Sprite PickFrameSprite()
    {
        if (frameSprites == null) return null;

        // 空欄(None)は数えない
        int count = 0;
        for (int i = 0; i < frameSprites.Length; i++)
        {
            if (frameSprites[i] != null) count++;
        }
        if (count == 0) return null;

        int target = UnityEngine.Random.Range(0, count);
        for (int i = 0; i < frameSprites.Length; i++)
        {
            if (frameSprites[i] == null) continue;
            if (target == 0) return frameSprites[i];
            target--;
        }
        return null;
    }
}
