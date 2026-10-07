using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// チャット1行分の部品。Prefab化してContent直下に何個も並べておく。
/// スクリプトは中身(テキスト・色)を書き換えるだけで、見た目の設計はPrefab側で行う。
/// 並びは「アイコン | 名前(Header)の下にコメント(Text)」。
/// </summary>
public class ChatRow : MonoBehaviour
{
    [Header("参照(Prefab内でつなぐ)")]
    [SerializeField] Image background;   // 行全体の背景(通常は透明、スパチャは色付き)
    [SerializeField] Image avatar;       // アイコン(任意)
    [SerializeField] TMP_Text header;    // 名前(スパチャは「名前 ¥金額」)
    [SerializeField] TMP_Text text;      // 通常コメント / スパチャ本文

    [Header("通常コメントの見た目")]
    [SerializeField] Color normalBackground = new Color(0, 0, 0, 0);
    [SerializeField] Color normalTextColor = Color.white;
    [SerializeField] string nameColorHex = "B0B0B8"; // 名前の色

    public void SetNormal(string user, string msg)
    {
        // 通常コメントの見た目を設定
        background.color = normalBackground;     // 背景は透明
        header.gameObject.SetActive(true);       // 名前を表示(本文の上に出す)
        header.color = NameColor();              // 名前の色
        header.text = user;                      // 名前
        text.gameObject.SetActive(true);         // 本文は表示
        text.color = normalTextColor;            // 本文の色は白
        text.text = msg;                         // 本文
        PaintAvatar(user);                       // ユーザー名ごとに決まった色を付ける(仮アイコン)
        gameObject.SetActive(true);              // 行を表示
    }

    public void SetSuper(string user, int yen, string msg, Color bg, Color fg)
    {
        // スパチャの見た目を設定
        background.color = bg;                           // 背景色を設定
        header.gameObject.SetActive(true);               // ヘッダーを表示
        header.color = fg;                               // ヘッダーの文字色を設定
        header.text = user + "  ¥" + yen.ToString("N0"); // ユーザー名と金額を表示
        text.gameObject.SetActive(msg.Length > 0);       // 本文がある場合のみ表示
        text.color = fg;                                 // 本文の文字色を設s定
        text.text = msg;                                 // 本文を表示
        PaintAvatar(user);                               // ユーザー名ごとに決まった色を付ける(仮アイコン)
        gameObject.SetActive(true);                      // 行を表示
    }

    // 名前の色(nameColorHex)。読めなければグレー
    Color NameColor()
    {
        Color c;
        if (ColorUtility.TryParseHtmlString("#" + nameColorHex, out c)) return c;
        return Color.gray;
    }

    // ユーザー名ごとに決まった色を付ける(仮アイコン。後でSpriteに差し替え可)
    void PaintAvatar(string user)
    {
        if (!avatar) return;                                      // avatarが設定されていない場合は何もしない
        Random.State st = Random.state;                           // 現在の乱数状態を保存
        Random.InitState(user.GetHashCode());                     // ユーザー名のハッシュ値を乱数の種にする
        avatar.color = Color.HSVToRGB(Random.value, 0.35f, 0.85f); // HSVで色相をランダムに決める(彩度と明度は固定)
        Random.state = st;                                        // 乱数状態を元に戻す
    }
}