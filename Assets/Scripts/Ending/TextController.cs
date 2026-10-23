using System.Collections;
using TMPro;
using UnityEngine;

public class TextController : MonoBehaviour
{
    [SerializeField][Header("テキストを表示させるテキスト")] private TextMeshProUGUI targetText;
    [SerializeField][Header("文字の表示間隔(秒)")] private float textSpeed = 0.1f;

    [SerializeField][Header("最大表示行数")] private int maxLines = 4;

    private string message = ""; // 表示したい文の全文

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
        // 余分な制御文字（\r）を削除して全文を保持
        message = textToDisplay.Replace("\r", "");

        // すでに再生中のコルーチンがあれば停止する
        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
        }

        textCoroutine = StartCoroutine(ViewText(message));
    }

    /// <summary>
    /// 1文字ずつ表示するコルーチン
    /// </summary>
    private IEnumerator ViewText(string text)
    {
        isMoveText = true;
        targetText.text = "";

        foreach (char c in text.ToCharArray())
        {
            targetText.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        isMoveText = false;
        textCoroutine = null;
    }

    /// <summary>
    /// 画面がタップされたときに呼ばれるメソッド
    /// </summary>
    public void ClickScreen()
    {
        // 文字送り中の場合文字送りを強制終了する
        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
            textCoroutine = null;
            isMoveText = false;
        }

        // 全文を即座にすべて表示する
        targetText.text = message;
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
}