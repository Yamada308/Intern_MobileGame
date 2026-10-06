using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// チャット欄の表示担当。行Prefabの生成、古い行の削除、スクロールだけを行う。
/// 何を流すか・いつ流すかは知らない。
/// </summary>
public class ChatView : MonoBehaviour
{
    [SerializeField] ScrollRect scroll;
    [SerializeField] Transform content;      // Scroll View/Viewport/Content
    [SerializeField] ChatRow rowPrefab;      // 行のPrefab(通常・スパチャ兼用)
    [SerializeField] int maxMessages = 100;  // 古い行を消すための上限。0以下で無制限
    [SerializeField] TMP_Text previewText;   // 任意:画面下のチャットバー

    // エディタに置いた見本の行を消す(他のスクリプトが流し始める前に)
    void Awake()
    {
        for (int i = content.childCount - 1; i >= 0; i--) // 後ろから消す
            DestroyImmediate(content.GetChild(i).gameObject);
    }

    /// 通常コメントを1行追加して、その行を返す
    public ChatRow AddMessage(string user, string msg)
    {
        var row = Instantiate(rowPrefab, content); // 行Prefabを生成し、contentの子にする
        row.SetNormal(user, msg);
        if (previewText) previewText.text = user + "  " + msg;
        AfterAdd();
        return row;
    }

    /// スパチャを1行追加して、その行を返す(色は呼び出し側が決めて渡す)
    public ChatRow AddSuperChat(string user, int yen, string msg, Color background, Color textColor)
    {
        var row = Instantiate(rowPrefab, content);
        row.SetSuper(user, yen, msg, background, textColor);
        AfterAdd();
        return row;
    }

    void AfterAdd()
    {
        // 古い行を消す
        while (maxMessages > 0 && content.childCount > maxMessages)
            DestroyImmediate(content.GetChild(0).gameObject);
        StartCoroutine(ScrollToBottom());
    }

    IEnumerator ScrollToBottom()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition = 0f;
    }
}