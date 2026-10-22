using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum EndingType
{
    True = 1,   // トゥルー
    Happy,      // ハッピー
    Bad,        // バッド

}

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance { get; private set; }

    /// <summary>
    /// 現在のエンディングタイプ
    /// </summary>
    public EndingType currentEndingType;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// エンディングタイプの設定
    /// </summary>
    /// <param name="endType"></param>
    public void SetEndingType(EndingType endType)
    {
        currentEndingType = endType;
    }

    /// <summary>
    /// エンディングタイプの取得
    /// </summary>
    /// <returns></returns>
    public EndingType GetEndingType()
    {
        return currentEndingType;
    }

    /// <summary>
    /// 外部から種類を指定してテキスト配列を受け取るメソッド
    /// </summary>
    public string[] GetText()
    {

        return currentEndingType switch
        {
            EndingType.True => truePages,
            EndingType.Happy => happyPages,
            EndingType.Bad => badPages,
            _ => badPages,
        };
    }


    private string[] truePages = new string[]
    {
        "「みんな！今日もありがとー！」\r\n『今日もめっちゃ楽しかった！』\r\n『ほんと最高の配信だった！』\r\n「へへっ！みんなのおかげ！」",
        "「うわすごい！見てよこれ！」\r\n「最高同接！高評価も最多！」\r\n「こんなに来てくれるなんて！」\r\n画面の数字は伸び続けていた。",
        "『なんか調子乗りすぎじゃね？』\r\n歓声の中に、一つの棘が混じる。\r\n「……え？」\r\n一瞬、彼女の笑顔が止まった。",
        "『ずっと応援するからね！』\r\n『次の配信も楽しみ！』\r\n『もっと有名になれー！』\r\n棘はたちまち歓声に埋もれた。",
        "「……よし！次は何しよ！？」\r\n「コラボ？イベント？両方！」\r\n「全国ツアー？ありあり！」\r\n「待って！いっそ海外とか！？」",
        "『どんどんデカくなってるｗ』\r\n『どこまでもついていくぜ！』\r\n「よーし！全部やっちゃお！」\r\n彼女にとってはまだ助走らしい。",
    };


    private string[] happyPages = new string[]
    {
        "「みんな！今日もありがとー！」\r\n『今日もめっちゃ楽しかった！』\r\n『ほんと最高の配信だった！』\r\n「へへっ！みんなのおかげ！」",
        "「うわすごい！見てよこれ！」\r\n「最高同接！高評価も最多！」\r\n「こんなに来てくれるなんて！」\r\n画面の数字は伸び続けていた。",
        "『なんか調子乗りすぎじゃね？』\r\n歓声の中に、一つの棘が混じる。\r\n「……え？」\r\n一瞬、彼女の笑顔が止まった。",
        "『ずっと応援するからね！』\r\n『次の配信も楽しみ！』\r\n『もっと有名になれー！』\r\n棘はたちまち歓声に埋もれた。",
        "「……よし！次は何しよ！？」\r\n「コラボ？イベント？両方！」\r\n「全国ツアー？ありあり！」\r\n「待って！いっそ海外とか！？」",
        "『どんどんデカくなってるｗ』\r\n『どこまでもついていくぜ！』\r\n「よーし！全部やっちゃお！」\r\n彼女にとってはまだ助走らしい。",
    };

    private string[] badPages = new string[]
    {
        "「みんな！今日もありがとー！」\r\n『今日もめっちゃ楽しかった！』\r\n『ほんと最高の配信だった！』\r\n「へへっ！みんなのおかげ！」",
        "「うわすごい！見てよこれ！」\r\n「最高同接！高評価も最多！」\r\n「こんなに来てくれるなんて！」\r\n画面の数字は伸び続けていた。",
        "『なんか調子乗りすぎじゃね？』\r\n歓声の中に、一つの棘が混じる。\r\n「……え？」\r\n一瞬、彼女の笑顔が止まった。",
        "『ずっと応援するからね！』\r\n『次の配信も楽しみ！』\r\n『もっと有名になれー！』\r\n棘はたちまち歓声に埋もれた。",
        "「……よし！次は何しよ！？」\r\n「コラボ？イベント？両方！」\r\n「全国ツアー？ありあり！」\r\n「待って！いっそ海外とか！？」",
        "『どんどんデカくなってるｗ』\r\n『どこまでもついていくぜ！』\r\n「よーし！全部やっちゃお！」\r\n彼女にとってはまだ助走らしい。",
    };


}