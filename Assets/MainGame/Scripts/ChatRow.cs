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
    [SerializeField] Image frame;        // フレームの模様(任意。背景の上に重ねる画像。Raycast Target は OFF)
    [SerializeField] Image avatar;       // アイコン(任意)
    [SerializeField] TMP_Text header;    // 名前(スパチャは「名前 ¥金額」)
    [SerializeField] TMP_Text text;      // 通常コメント / スパチャ本文

    [Header("通常コメントの見た目")]
    [SerializeField] Color normalBackground = new Color(0, 0, 0, 0);
    [SerializeField] Color normalTextColor = Color.white;
    [SerializeField] string nameColorHex = "B0B0B8"; // 名前の色

    FontStyles baseHeaderStyle;   // Prefab のときの字体(太字などの元の状態)
    FontStyles baseTextStyle;

    void Awake()
    {
        if (header) baseHeaderStyle = header.fontStyle;
        if (text) baseTextStyle = text.fontStyle;
        // フレームは、見た目を設定されるまで隠しておく
        if (frame) frame.gameObject.SetActive(false);
    }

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
        header.text = "¥" + yen.ToString("N0") + "  " + user; // 金額を先に出す(名前が長くても、金額が切れないように)
        text.gameObject.SetActive(msg.Length > 0);       // 本文がある場合のみ表示
        text.color = fg;                                 // 本文の文字色を設定
        text.text = msg;                                 // 本文を表示
        PaintAvatar(user);                               // ユーザー名ごとに決まった色を付ける(仮アイコン)
        gameObject.SetActive(true);                      // 行を表示
    }

    /// テーマの見た目を反映する(SetNormal / SetSuper のあとに呼ぶ)。空や OFF の項目は、今の見た目のまま
    public void ApplyStyle(RowStyle style)
    {
        if (style == null) return;

        // コメントの背景
        if (style.backgroundSprite != null)
        {
            background.sprite = style.backgroundSprite;
            background.type = Image.Type.Sliced;   // 枠として、角を保ったまま伸び縮みさせる
        }
        if (style.overrideBackgroundColor)
        {
            background.color = style.backgroundColor;
        }

        // 名前と本文の色
        if (style.overrideTextColors)
        {
            header.color = style.headerColor;
            text.color = style.textColor;
        }

        // スワイプしたときの色(ON のときだけ。OFF は Prefab の色のまま)
        if (style.overrideSwipeColors)
        {
            SwipeableRow swipe = GetComponent<SwipeableRow>();
            if (swipe != null) swipe.SetTints(style.swipeLeftColor, style.swipeRightColor);
        }

        // 太字(ON のときだけ太くする。OFF は Prefab の字体のまま)
        FontStyles headerStyle = baseHeaderStyle;
        FontStyles textStyle = baseTextStyle;
        if (style.boldText)
        {
            headerStyle = headerStyle | FontStyles.Bold;
            textStyle = textStyle | FontStyles.Bold;
        }
        header.fontStyle = headerStyle;
        text.fontStyle = textStyle;

        // コメント1つぶんの高さ(0 なら Prefab のまま)
        LayoutElement layout = GetComponent<LayoutElement>();
        if (layout != null && style.minHeight > 0f)
        {
            layout.minHeight = style.minHeight;
        }

        // アイコン(出さない設定なら隠す。場所を残すかは keepAvatarSpace で決める)
        if (avatar != null)
        {
            if (style.showAvatar)
            {
                avatar.gameObject.SetActive(true);
                avatar.enabled = true;
                if (style.avatarSprite != null)
                {
                    avatar.sprite = style.avatarSprite;   // 形だけ変わる。人ごとの色は、そのまま残る
                }
            }
            else if (style.keepAvatarSpace)
            {
                avatar.gameObject.SetActive(true);
                avatar.enabled = false;                   // 絵は見えないが、場所と Spacing は残る
            }
            else
            {
                avatar.gameObject.SetActive(false);       // 場所ごと消える(文字が左に詰まる)
            }
        }

        // フレームの模様(登録の中からランダムに1つ。なければ隠す)
        if (frame == null) return;
        Sprite frameSprite = style.PickFrameSprite();
        bool hasFrame = frameSprite != null;
        frame.gameObject.SetActive(hasFrame);
        if (!hasFrame) return;

        frame.sprite = frameSprite;
        frame.type = Image.Type.Sliced;
        frame.color = style.frameColor;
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
