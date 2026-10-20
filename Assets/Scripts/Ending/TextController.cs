using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TextController : MonoBehaviour
{
    [SerializeField][Header("テキストを表示させるテキスト")] private TextMeshProUGUI targetText;
    [SerializeField][Header("文字の表示間隔(秒)")] private float textSpeed = 0.1f;
    [TextArea]
    [SerializeField] private string message = "あいうえお、テストメッセージ。"; // 表示したい全文

    [SerializeField][Header("1行あたりの文字数")] private int lineBreak = 15;
    [SerializeField][Header("最大表示行数")] private int maxLines = 4;

    private Coroutine textCoroutine;
    private bool isTyping = false; // 現在文字送り中かどうかのフラグ


    void Start()
    {
        // 試しに起動時に再生する場合
        MoveText(message);
    }

    /// <summary>
    /// 画面がタップされたときに自動で呼ばれるメソッド
    /// </summary>
    public void OnClick(PointerEventData eventData)
    {
        OnClickScreen();
    }

    /// <summary>
    /// ボタンや画面クリックから呼び出す用の一括スキップ、次へ進むメソッド
    /// </summary>
    public void OnClickScreen()
    {
        if (isTyping)
        {
            // 文字送り中の場合文字送りを強制終了し、全文を即座に表示する
            if (textCoroutine != null)
            {
                StopCoroutine(textCoroutine);
                textCoroutine = null;
            }

            // スキップされたときも15文字ごとの改行を反映させる
            targetText.text = InsertNewlines(message, lineBreak, maxLines);

            targetText.text = message; // 全文を表示
            isTyping = false;          // 文字送り中フラグを下ろす
        }
        else
        {
            // すでに全文が表示されている場合：
            // ここに「次のセリフに進める処理」や「ウィンドウを閉じる処理」を書くことができます
            Debug.Log("すでに全文表示されています。次のセリフへ進むなどの処理をここに書けます。");
        }
    }

    /// <summary>
    /// 指定したテキストを1文字ずつ表示する開始メソッド
    /// </summary>
    public void MoveText(string textToDisplay)
    {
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
        isTyping = true;    // 文字送りが始まったのでフラグを立てる

        targetText.text = ""; // 最初は空にする

        int charCount = 0; // 現在何文字目を表示しているかカウントする変数
        int currentLines = 1; // 現在の行数カウント

        foreach (char c in text.ToCharArray())
        {
            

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
            }
            targetText.text += c;

            ++charCount; // 1文字追加するごとにカウントを増やす

            yield return new WaitForSeconds(textSpeed);
        }

        isTyping = false;   // 文字送りが終わったらフラグを下ろす

        textCoroutine = null;
    }

    /// <summary>
    /// 文字列全体にN文字ごとの改行を挟む補助メソッド（スキップ用）
    /// </summary>
    private string InsertNewlines(string source, int interval, int limitLines)
    {
        string result = "";
        int charCount = 0;
        int currentLines = 1;

        for (int i = 0; i < source.Length; i++)
        {
            if (charCount > 0 && charCount % interval == 0)
            {
                currentLines++;
                if (currentLines > limitLines)
                {
                    // 最大行数を超えたらそれ以降は切り捨てる
                    break;
                }
                result += "\n";
            }

            result += source[i];
            charCount++;
        }
        return result;
    }
}
