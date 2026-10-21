using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TextController : MonoBehaviour
{
    [SerializeField][Header("テキストを表示させるテキスト")] private TextMeshProUGUI targetText;
    [SerializeField][Header("文字の表示間隔(秒)")] private float textSpeed = 0.1f;

    [SerializeField][Header("1行あたりの文字数")] private int lineBreak = 15;
    [SerializeField][Header("最大表示行数")] private int maxLines = 4;

    private string message = "あいうえお、テストメッセージ。"; // 表示したい文

    private Coroutine textCoroutine;
    private bool isMoveText = false; // 現在文字送り中かどうかのフラグ


    void Start()
    {

    }

    /// <summary>
    /// 指定したテキストを1文字ずつ表示する開始メソッド
    /// </summary>
    public void MoveText(string textToDisplay)
    {
        // \r（余分な制御文字）が混入しているとカウントが狂うため、あらかじめ削除する
        textToDisplay = textToDisplay.Replace("\r", "");

        // 現在の全文をしっかり保存する！
        message = textToDisplay;

        // すでに再生中のコルーチンがあれば停止する
        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
        }

        textCoroutine = StartCoroutine(ViewText(textToDisplay));
    }

    /// <summary>
    /// 1文字ずつ表示するコルーチン
    /// </summary>
    private IEnumerator ViewText(string text)
    {
        isMoveText = true;    // 文字送りが始まったのでフラグを立てる

        targetText.text = ""; // 最初は空にする

        int charCount = 0;      // 現在の行の文字数カウント
        int currentLines = 1;   // 現在の行数カウント

        foreach (char c in text.ToCharArray())
        {
            // もし文章に改行が含まれていた場合の処理
            if (c == '\n')
            {
                currentLines++;
                if (currentLines > maxLines)
                {
                    break;
                }
                charCount = 0;      // カウントをリセットして次の行の先頭にする
                targetText.text += c;
                continue;
            }

            // 15文字に達したら、かつ最後の文字でなければ改行コードを挟む
            if (charCount > 0 && charCount % lineBreak == 0)
            {
                ++currentLines;
                if (currentLines > maxLines)
                {
                    // 最大行数を超えた場合ここで止める
                    break;
                }

                targetText.text += "\n"; // 改行を追加
                charCount = 0;           // 自動改行したときも文字数カウントをリセット！
            }

            targetText.text += c;
            ++charCount; // 1文字追加するごとにカウントを増やす

            yield return new WaitForSeconds(textSpeed);
        }

        isMoveText = false;   // 文字送りが終わったらフラグを下ろす
        textCoroutine = null;
    }

    /// <summary>
    /// 画面がタップされたときに呼ばれるメソッド
    /// </summary>
    public void ClickScreen()
    {
        // 文字送り中の場合文字送りを強制終了し、全文を即座に表示する
        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
            textCoroutine = null;
        }

        // スキップされたときも15文字ごとの改行 ＋ ユーザー改行のカウントリセットを反映させる
        targetText.text = InsertNewlines(message, lineBreak, maxLines);
    }

    /// <summary>
    /// 文字表示中かどうか外部から読み取り
    /// </summary>
    public bool GetIsMoveText => isMoveText;

    /// <summary>
    /// 文字表示中かどうか外部から書き込み
    /// </summary>
    public void SetIsMoveText(bool IsMove)
    {
        isMoveText = IsMove;
    }

    /// <summary>
    /// 文字列全体にN文字ごとの改行を挟む補助メソッド（スキップ用）
    /// </summary>
    private string InsertNewlines(string source, int interval, int limitLines)
    {
        // ここでも同様に \r を取り除く
        source = source.Replace("\r", "");

        string result = "";
        int charCount = 0;
        int currentLines = 1;

        for (int i = 0; i < source.Length; i++)
        {
            char c = source[i];

            // 入力された文で改行を検知した場合
            if (c == '\n')
            {
                currentLines++;
                if (currentLines > limitLines)
                {
                    break;
                }
                charCount = 0; // カウントリセット
                result += c;
                continue;
            }

            if (charCount > 0 && charCount % interval == 0)
            {
                currentLines++;
                if (currentLines > limitLines)
                {
                    // 最大行数を超えたらそれ以降は切り捨てる
                    break;
                }
                result += "\n";
                charCount = 0; // 自動改行時もリセット
            }

            result += c;
            charCount++;
        }
        return result;
    }
}