using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum EndingType
{
    None,
    True,   // トゥルー
    Happy,      // ハッピー
    Bad,        // バッド

}

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance { get; private set; }

    [SerializeField][Header("エンディングの画像を表示するイメージ")] private Image itemImage;

    [SerializeField][Header("トゥルーの画像")] private Sprite trueSprite;
    [SerializeField][Header("ハッピーの画像")] private Sprite happySprite;
    [SerializeField][Header("バッドの画像")] private Sprite badSprite;

    [SerializeField]
    [Header("トゥルーBGM")] private AK.Wwise.Event trueBGM;

    [SerializeField]
    [Header("ハッピーBGM")] private AK.Wwise.Event happyBGM;

    [SerializeField]
    [Header("バットBGM")] private AK.Wwise.Event badBGM;

    [SerializeField]
    [Header("BGM切り替えのフェード時間1000 = 1s")] private int BGMFadeMs = 1000;

    /// <summary>
    /// 現在のエンディングタイプ
    /// </summary>
    public EndingType currentEndingType = 0;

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
        EndingManager.Instance.UpdateEndingType();

    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public void UpdateEndingType()
    {
        // 今回取ったリザルトのランクを取得
        string rank = PlayerSaveDataManager.Instance.Data.lastRank;

        // ハッピーエンドをすでに解放しているか確認する
        bool hasUnlockedHappy = PlayerSaveDataManager.Instance.Data.unlockedEnding.Contains(EndingType.Happy);

        // バッドエンドをすでに解放しているか確認する
        bool hasUnlockedBad = PlayerSaveDataManager.Instance.Data.unlockedEnding.Contains(EndingType.Bad);

        // ランクによってエンディングが変わる
        if (rank == "S" && hasUnlockedHappy && hasUnlockedBad)
        {
            currentEndingType = EndingType.True;
        }
        else if (rank == "A" || rank == "S")
        {
            currentEndingType = EndingType.Happy;
        }
        else
        {
            currentEndingType = EndingType.Bad;
        }

        UpdateImage();
        UpdateBGM();

        // 見たエンディングを保存する
        SaveUnlockedEnding();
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

    /// <summary>
    /// エンディングがまだ未登録であればセーブデータのリストに追加して保存する
    /// </summary>
    private void SaveUnlockedEnding()
    {
        var saveData = PlayerSaveDataManager.Instance.Data;

        // リストが初期化されていない場合の安全対策
        saveData.unlockedEnding ??= new List<EndingType>();

        // まだリストに含まれていなければ追加する
        if (!saveData.unlockedEnding.Contains(currentEndingType))
        {
            saveData.unlockedEnding.Add(currentEndingType);

            // PlayerSaveDataManager の Save() を呼んでファイルに書き出す
            PlayerSaveDataManager.Instance.Save();

            //Debug.Log($"新しいエンディングを解放・記録しました: {currentEndingType}");
        }
    }

    private void UpdateImage()
    {
        switch (currentEndingType)
        {
            case EndingType.True:
                itemImage.sprite = trueSprite;
                break;
            case EndingType.Happy:
                itemImage.sprite = happySprite;
                break;
            case EndingType.Bad:
                itemImage.sprite = badSprite;
                break;
        }
    }

    private void UpdateBGM()
    {
        //AudioMManagerが存在しないときは何もしない
        if(AudioManager.Instance == null)
        {
            return;
        }

        //タイプごとに分け、再生するWwise側のイベントを選ぶ
        AK.Wwise.Event BGM = currentEndingType switch
        {
            EndingType.True => trueBGM,
            EndingType.Happy => happyBGM,
            EndingType.Bad => badBGM
        };

        //AudioManager側で処理
        AudioManager.Instance.PlayBGM(BGM, BGMFadeMs);
    }

    private string[] truePages = new string[]
    {
        "「みんな！今日もありがとー！」  \r\n『今日もめっちゃ楽しかった！』  \r\n『ほんと最高の配信だった！』  \r\n「へへっ、嬉しい！またね！」",
        "「……ふぅ」  \r\n賑わいが消え、部屋が静まる。  \r\n「……うん、うまくいった」  \r\n「……今日こそ、やるぞ」",
        "「……はぁ」\r\n「……よし」\r\nスマホを手に取る。\r\nずっといてくれた名前を探す。",
        "開いて閉じて、書いては消す。  \r\n「急に送ったら変かな……」  \r\n大勢の前より心臓がうるさい。  \r\n伸びをしても落ち着かない。",
        "「んーーー……」  \r\nあとは、ここを押すだけ。\r\n「……よし、送るぞ、わたし！」  \r\n震える指で送信を押した。",
        "「…………」  \r\n「……送っちゃった」  \r\n胸にスマホを抱えて息をつく。  \r\n口元が、小さくゆるんでいた。",
        "True End",
    };


    private string[] happyPages = new string[]
    {
        "「みんな！今日もありがとー！」\r\n『今日もめっちゃ楽しかった！』\r\n『ほんと最高の配信だった！』\r\n「へへっ！みんなのおかげ！」",
        "「うわすごい！見てよこれ！」\r\n「最高同接！高評価も最多！」\r\n「こんなに来てくれるなんて！」\r\n画面の数字は伸び続けていた。",
        "『なんか調子乗りすぎじゃね？』\r\n歓声の中に、一つの棘が混じる。\r\n「……え？」\r\n一瞬、彼女の笑顔が止まった。",
        "『ずっと応援するからね！』\r\n『次の配信も楽しみ！』\r\n『もっと有名になれー！』\r\n棘はたちまち歓声に埋もれた。",
        "「……よし！次は何しよ！？」\r\n「コラボ？イベント？両方！」\r\n「全国ツアー？ありあり！」\r\n「待って！いっそ海外とか！？」",
        "『どんどんデカくなってるｗ』\r\n『どこまでもついていくぜ！』\r\n「よーし！全部やっちゃお！」\r\n彼女にとってはまだ助走らしい。",
        "Happy End",
    };

    private string[] badPages = new string[]
    {
        "「はーい！今日もやってくよ！」 \r\n『きたきた！』  \r\n『今日も無駄にデカい声だな』  \r\n『アンチ全員黙らせてくれｗ』",
        "「黙らせる気はないんだけどー」  \r\n「文句あるなら言ってみな！」 \r\nささいな口論が話題になった。 \r\n彼女は成功だと思ってしまった。",
        "『また同じことやってるよ』\r\n『ムカつく顔してんなお前』\r\n『今日も大暴れ期待してるw』\r\nいつしかファン層まで変わった。",
        "「わたしの顔がムカつく！？」\r\n「画面見なきゃいいじゃん！」\r\n『その態度がムカつくんだよ』\r\n「あはっ！それ待ってた！！」",
        "『前みたいな配信が好きだった』  \r\n「えっ？今の方が人気じゃん！」  \r\n「ほら！最高同接また更新！」  \r\n彼女の目は数字ばかり見ている。",
        "「さーて！次の相手は！？」\r\n火の中へ、笑って飛び込む。\r\n『……今までありがとう』\r\nその一言も流れて消えていった。",
        "Bad End",
    };


}