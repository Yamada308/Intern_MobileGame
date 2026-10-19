using UnityEngine;

/// <summary>
/// 数字の画像 0〜9 のセット(スキン1種類ぶん)。
/// Project ビューで右クリック → Create → StreamGame → Digit Set で作る。
/// スコア用・コンボ用は、別々のセットを作って使い分ける。
/// 画像の高さはそろえておくと、きれいに並ぶ。
/// </summary>
[CreateAssetMenu(menuName = "StreamGame/Digit Set", fileName = "DigitSet")]
public class DigitSet : ScriptableObject
{
    [Header("0〜9 の画像(順番どおりに入れる)")]
    [SerializeField] Sprite[] digits = new Sprite[10];

    [Header("任意")]
    [SerializeField] Sprite comma;   // 3桁区切りの「,」。空なら区切りは出さない
    [SerializeField] Sprite suffix;  // 数字の右につく単位の画像(例: 「円」)。空なら何もつけない

    /// 数字(0〜9)の画像。なければ null
    public Sprite GetDigit(int d)
    {
        if (digits == null || d < 0 || d >= digits.Length) return null;
        return digits[d];
    }

    public Sprite Comma
    {
        get { return comma; }
    }

    public Sprite Suffix
    {
        get { return suffix; }
    }

    /// 全ての数字の中で、いちばん幅が広い画像の「縦に対する横の比率」(桁の幅をそろえたいとき用)
    public float MaxAspect()
    {
        float best = 0f;
        if (digits == null) return best;

        for (int i = 0; i < digits.Length; i++)
        {
            if (digits[i] == null) continue;
            float a = digits[i].rect.width / digits[i].rect.height;
            if (a > best) best = a;
        }
        return best;
    }
}
